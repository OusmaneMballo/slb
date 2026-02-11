# Use timedata service

This article describes how to use the TimeData service API to store, read and subscribe to time series data.

## Prerequisite

- Reference **Slb.Planck.Apis.TimeData.Client** library in your project
- Register the TimeData client to the dependency injection:

```csharp
// If you only need RPC calls (data write / data read), register the RPC client this way
builder.Services.AddPlanckHttpClient<ITimeDataRpcClient, TimeDataRpcClient>("timedata");

// If you need RPC calls, events & subscriptions, register the following (DO NOT REGISTER BOTH)
builder.Services.AddPlanckHttpClient<ITimeDataClient, TimeDataClient>("timedata");
```

## Contexts concepts

- TimeData service works with contexts. There are 2 kind of contexts:
  - **ReadWrite** contexts which can be used for both writring and reading time series data
  - **ReadOnly** contexts which can only be used to read time series data
- A context is defined as a set of properties
- ReadWrite contexts must define a **WellboreId** and a **Producer**
- Each context contains its own set of channels
- ReadOnly contexts are composed of **composite channels** whose data can come from different ReadWrite contexts over different time periods.
- TimeData service automatically generates a **ReadOnly** context for each well. 
  - Its channels will be a union of all channels from ReadWrite contexts of the same well
  - If a channel is defined on several ReadWrite contexts, the ReadOnly context will point to the context which created the channel the first. The end-user can change it through a dedicated Web UI.
- Example: *ChannelX* is available in both *ReadWriteContextA* and *ReadWriteContextB*. On a ReadOnly context, *ChannelX* can be composed of data coming from *ReadWriteContextA* over *TimePeriod1* and *ReadWriteContextB* over *TimePeriod2* where *TimePeriod1* and *TimePeriod2* do not overlap
- In other words: *HoistingSystem.HKH* is acquired from both *Presto* and *Wits*. At the well level, *HoistingSystem.HKH* can be composed of data coming from *Presto* from *March, 7th to March, 14th* and *Wits* from *March, 14th to March 22nd*

```mermaid
gantt
    title Composite HoistingSystem.HKH on the Well ReadOnly Context
    dateFormat YYYY-MM-DD
    section Presto Ctx

    HoistingSystem.HKH Presto  :a1, 2022-03-07, 15d

    section Wits Ctx

    HoistingSystem.HKH Wits :a1, 2022-03-07, 15d

    section Well Ctx

    HoistingSystem.HKH Presto :a1, 2022-03-07, 7d
    HoistingSystem.HKH Wits :a1, 2022-03-14, 8d
    HoistingSystem.HKH (composite) :a1, 2022-03-07, 15d
```

## Data storage

All stored data must be associated to a writer session. A writer session represents a data partition of a single channel within a single ReadWrite context.

Constraints:

- For one single writer session, the timestamps of the values must always be **strictly increasing** within a single **SaveChannelData** request AND between consecutive requests.
- Timestamp must not exceed 15 minutes in the future compared to DateTime.UtcNow at the request time (except for few specific channels).

There are 2 workflows to write time series to TimeData service: [realtime](#realtime-workflow) & [historical](#historical-workflow)

### Realtime workflow

- **Get or Create the ReadWrite context**

  - For now, make sure at most 1 context per wellbore is created for a (set of) service(s) in order to not break existing Connect BHA workflows.

```csharp
    var context = (await client.PostAsync<GetOrCreateWriterContextResponse>(new GetOrCreateWriterContextRequest
    {
        Producer = "Pason", // Slb system or third party operator producing the data ("Slb.DrillOps", "Slb.Maxwell", "Slb.GN5", "Novos", "Pason", etc.)
        WellboreId = wellboreId, // Retrieved from Businesses service
        Metadata = new Dictionary<string, string>
        {
            { "Protocol", "Wits" }
        }
    })).Context;
```

- **Start the real-time writer sessions**

  - Initiates writer sessions for the specified channels in the specified ReadWrite context. 
  - Session identifiers returned have to be used in subsequent **SaveChannelData** requests.
  - Sessions have long lifetimes (generally the lifetime of the service) but persisting session identifiers is considered as a bad practice and must be avoided.
  - As soon as a first data is written to a real-time session, this one becomes the active session for the associated channel in the associated context. This means that all data read for that channel on that context from the first written timestamp will belong to this writer session.
  - If any, the previously active real-time sessions are automatically marked as stopped and no more data can be written to those ones.

```csharp
    const string channelA = "HoistingSystem.HKH", unitA = "ft",
                 channelB = "SPT_1.SPT_1FFT",     unitB = "1/min",
                 channelC = "MyTextChannel";

    var sessions = (await client.PostAsync<StartWriterSessionsResponse>(new StartWriterSessionsRequest
    {
        ContextId = context.Id,
        Descriptions = new[]
        {
            new WriterSessionDescription { ChannelName = channelA, Unit = unitA, DataType = TimeDataType.Number },         // Scalar
            new WriterSessionDescription { ChannelName = channelB, Unit = unitB, DataType = TimeDataType.ArrayOfNumbers }, // Array
            new WriterSessionDescription { ChannelName = channelC, DataType = TimeDataType.Text }                          // Text
        }
    })).WriterSessionIds;

    var sessionA = sessions[channelA];
    var sessionB = sessions[channelB];
    var sessionC = sessions[channelC];
```

- **Store time series**

  - The whole save operation is asynchronous:
    - Data validations is performed synchronously
    - Data storage is asynchronous meaning the data is not immediately available for data readers ; a very short time period (few milliseconds) is usually required

```csharp
    var now = DateTime.UtcNow;

    await client.PostAsync<SaveChannelDataResponse>(new SaveChannelDataRequest
    {
        ScalarData = new[]
        {
            new ScalarChannelData
            {
                WriterSessionId = sessionA,
                Values = new [] 
                { 
                    new ScalarValue { Time = now.AddSeconds(-2), Value = 1.0 },
                    new ScalarValue { Time = now.AddSeconds(-1), Value = 2.0 }
                }                    
            }
        },
        ArrayData = new[]
        {
            new ArrayChannelData
            {
                WriterSessionId = sessionB,
                Values = new [] { new ArrayValue { Time = now, Value = new [] { 1.5, 2.5 } } }
            }
        },
        TextData = new[]
        {
            new TextChannelData
            {
                WriterSessionId = sessionC,
                Values = new [] { new TextValue { Time = now, Value = "My text value" } }
            }
        }
    });
```

### Historical workflow

Also known as *data patching* or *gap filling* (example: LAS/CSV file import). This is for replacing data on a specified ReadWrite context.

- **Start the historical writer sessions** 

  - The only difference with real-time sessions request is the extra **HistoricalDataUpdate** property set to **true**
  - Data written through the session will not be visible when reading the channel data until the session is explicitely stopped

```csharp
    const string channelA = "HoistingSystem.HKH", unitA = "ft",
                 channelB = "SPT_1.SPT_1FFT",     unitB = "1/min",
                 channelC = "MyTextChannel";

    var sessions = (await client.PostAsync<StartWriterSessionsResponse>(new StartWriterSessionsRequest
    {
        ContextId = context.Id,
        Descriptions = new[]
        {
            new WriterSessionDescription { ChannelName = channelA, Unit = unitA, DataType = TimeDataType.Number },         // Scalar
            new WriterSessionDescription { ChannelName = channelB, Unit = unitB, DataType = TimeDataType.ArrayOfNumbers }, // Array
            new WriterSessionDescription { ChannelName = channelC, DataType = TimeDataType.Text }                          // Text
        },
        SessionType = SessionType.Historical // <= Historical sessions specified here
    })).WriterSessionIds;

    var sessionA = sessions[channelA];
    var sessionB = sessions[channelB];
    var sessionC = sessions[channelC];
```

- **Store time series**

  - The only difference with real-time sessions is that the save operation is fully synchronous.  

- **Stop writer sessions**

  - This **commits** all the data stored in those sessions
  - All channel data written through the session becomes available for the channel on the data time index ranges provided through the **SaveChannelData**
  - All existing channel data are replaced on those index ranges and are not visible anymore when reading the channel data
  - Mark the sessions as stopped meaning no more data can be written to those sessions

```csharp
    await client.PostAsync<StopWriterSessionsResponse>(new StopWriterSessionsRequest
    {
        WriterSessionIds = new[] { sessionA, sessionB, sessionC }
    });
```

## Data read

One way to read time series data is through the read APIs where the client pulls data from TimeData service. 
The end points are:

- **ReadLast** to get the last stored value corresponding to the one having the greatest timestamp
- **ReadRange** to get the data between 2 timestamps
- **ReadAt** to get one single value near or at a specified timestamp

For all the above mentioned endpoints, the following things can be specified:

- **ScalarQueries** corresponding to scalar channels requests
- **ArrayQueries** corresponding to array channels requests
- **TextQueries** corresponding to text channels requests
- **ContextId** to specify from which context the data has to be read. WellId represents the "active" ReadOnly context for the specified well.

TimeData is optimized to serve Real-Time data. The persistent database is usually not accessed when reading recently stored data. 

## Subscriptions (for C\# backend dev)

The other way to read time series data is through subscriptions where TimeData pushes new incoming data to the subscriber.

Call the suitable subscription method on the client. [Here is the interface](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/api-timedata-v1/src/TimeData.Client/ITimeDataClient.cs). Those calls are non-blocking and never fail.

```csharp
    public interface ITimeDataClient
    {
        /// <summary>
        /// Basic subscribe to time data
        /// This method never fails, however ensure the SubscriptionParameters provided are correct
        /// In case the underlying subscription to TimeData is experiencing issues, the client will resubscribe automatically
        /// </summary>
        /// <param name="parametersFactoryFunction">Function that takes the last received subscription event and returns the new parameters used to create the subscription</param>
        /// <param name="eventHandler">Called each time the subscription-providing service publishes new data for the subscription</param>
        /// <returns>Subscription identifier</returns>
        string BasicSubscribe(
            Func<BasicSubscriptionEvent, SubscriptionParameters> parametersFactoryFunction,
            Action<BasicSubscriptionEvent> eventHandler);

        /// <summary>
        /// Synchronized subscribe to time data
        /// This method never fails, however ensure the SubscriptionParameters provided are correct
        /// In case the underlying subscription to TimeData is experiencing issues, the client will resubscribe automatically
        /// </summary>
        /// <param name="parametersFactoryFunction">Function that takes the last received subscription event and returns the new parameters used to create the subscription</param>
        /// <param name="eventHandler">Called each time the subscription-providing service publishes new data for the subscription</param>
        /// <returns>Subscription identifier</returns>
        string SynchronizedSubscribe(
            Func<SynchronizedSubscriptionEvent, SubscriptionParameters> parametersFactoryFunction,
            Action<SynchronizedSubscriptionEvent> eventHandler);

        /// <summary>
        /// Unsubscribe from time data
        /// This method never fails
        /// </summary>
        /// <param name="subscriptionId">Subscription identifier</param>
        void Unsubscribe(string subscriptionId);
    }
```

### Subscriptions client behavior

- There is a mechanism behind the scene that periodically checks if the subscription is still correctly registered in TimeData service.
- All error handling is managed by the client library. As soon as there is an error (Packet loss / TimeData service restart / other failures), the client automatically re-subscribes and calls the parametersFactoryFunction you provide to one of the 2 subscribe methods.
- The retry logic is hidden within the client library. You don't have to worry about failures. The main thing to be careful at is the "StartTime" of the subscriptions that must be computed at the time the parametersFactoryFunction is invoked.
- All the async aspect is managed by a background thread within the client library.

## Data discovery

TimeData exposes discovery end points to browse all channels with their parent context:

- **GetContextsForWell** to get all the contexts for a well with the ability to filter on the context type (read/write vs readonly)
- **GetChannelsStates** to get all channels including their unit and data type with filtering capabilities on wellbore, context, channel names. Additional information can be returned such as the channel bounds.

