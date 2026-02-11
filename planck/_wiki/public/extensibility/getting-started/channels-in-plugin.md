# Manipulating DrillOps channels from a plugin

In this tutorial we will explain step by step how your plugin can use DrillOps data channels, with some code examples.

For this tutorial we will reuse the Helloworld-Plugin sample and we will cover:

1. Installation and subscription to TimeData service
1. Creation of TimeData Service class
1. Write data channel
1. Read data channel
1. Test the read and write end-points in debug mode
1. Use data channel from web application plugin

## Installation and subscription to TimeData Services

Right click on your Plugin project and select `Manage NuGet Packages...`. Install the following packages:

- Slb.Planck.Apis.Businesses.Client
- Slb.Planck.Apis.TimeData.Client

Open the `Program.cs` file, and inject the two following clients to use `businesses` and `timedata` services

```C# title="C#" linenums="1"
using Slb.Planck.Apis.Businesses.Client;
using Slb.Planck.Apis.TimeData.Client;
...
builder.Services.AddPlanckHttpClient<IBusinessesClient, BusinessesClient>("businesses");
builder.Services.AddPlanckHttpClient<ITimeDataClient, TimeDataClient>("timedata");
```

## Creation of the TimeData service class

Create a new folder named `Objects` in your project library.
In the `Objects` folder create a new class named `TimeDataChannel` and past the following code:

```C# title="C#" linenums="1"
namespace Slb.Planck.Helloworld.Objects;

public class TimeDataChannel
{
    public string Mnemonic { get; set; }

    public string QuantityName { get; set; }

    public string Unit { get; set; }

    public double[] Values { get; set; }

    public DateTime[] TimeIndex { get; set; }
}
```

Create a new folder named `Services`. In this folder create an interface named `ITimeDataClientService` and paste the following code

```C# title="C#" linenums="1"
using Slb.Planck.Helloworld.Objects;

namespace Slb.Planck.Helloworld.Services;

public interface ITimeDataClientService
{
    Task WriteDataAsync();

    Task<List<TimeDataChannel>> ReadDataAsync();
}
```

We will implement the `ITimeDataClientService` interface within a class named `TimeDataClientService`, in the same folder.

```C# title="C#" linenums="1"
namespace Slb.Planck.Helloworld.Services;

public class TimeDataClientService : ITimeDataClientService
{
    const string channelA = "FlowLineSystem.PRS";
    const string unitA = "Pa";
    const string channelB = "FlowLineSystem.GTMP";
    const string unitB = "K";

    private readonly IBusinessesClient _businessesClient;
    private readonly ITimeDataClient _timeDataClient;
    private readonly ILogger _logger;

    public TimeDataClientService(
        IBusinessesClient businessesClient,
        ITimeDataClient timeDataClient,
        ILogger logger)
    {
        _businessesClient = businessesClient ?? throw new ArgumentNullException(nameof(businessesClient));
        _timeDataClient = timeDataClient ?? throw new ArgumentNullException(nameof(timeDataClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    ...
}
```

**Note**: This class will also used `IBusinessesClient` & `ILogger` interfaces.

The `TimeDataClientService` must be injected in the main `program.cs` in order to be used by the plugin controller:

```C# title="C#"
using Slb.Planck.Helloworld.Services;
...
builder.Services.AddSingleton<ITimeDataClientService, TimeDataClientService>()
```

The controller can now use the `ITimeDataClientService` interface.
Open the controller file, and inject `ITimeDataClientService` & `ILogger` interfaces. We can now define two new APIs: `writeTimeData` & `readTimeData`:

```C# title="C#" linenums="1"
private readonly ITimeDataClientService _timeDataClientService;

public HelloworldController(
    ITimeDataClientService timeDataClientService,
    ILogger logger)
{
    _timeDataClientService = timeDataClientService ?? throw new ArgumentNullException(nameof(timeDataClientService));
    _logger = logger;
}

[HttpPost("writeTimeData")]
public async Task<ActionResult> writeTimeData()
{
    try
    {
        await _timeDataClientService.WriteDataAsync();
        return Ok();
    }
    catch (Exception ex)
    {
        return BadRequest(ex.Message);
    }
}

[HttpGet("readTimeData")]
public async Task<List<TimeDataChannel>> readTimeData()
{
    try
    {
        return await _timeDataClientService.ReadDataAsync();
    }
    catch (Exception ex)
    {
        _logger.LogDebug("readTimeData ERROR: {0}", ex.Message);
        return new List<TimeDataChannel>();
    }
}
```

We can now implement the `Write` and `Read` data methods.

## Write Data channel

To implement the `WriteDataAsync` method in `TimeDataClientService` class by copying the following code:

```C# title="C#" linenums="1"
 public async Task WriteDataAsync()
 {
    var activeWell = await _businessesClient.GetActiveWellInfoAsync(new GetActiveWellInfoRequest());
    string wellboreId = activeWell.ActiveWell?.ActiveWellbore.Id;

    _logger.LogInformation("Active Well with wellbore found");

    var contextRequest = new GetOrCreateWriterContextRequest
    {
        Producer = "HelloWorld",
        WellboreId = wellboreId,
        Metadata = new Dictionary<string, string>
        {
            { "Protocol", "protocol1" }
        }
    };

    var timeContext = (await _timeDataClient.GetOrCreateWriterContextAsync(contextRequest)).Context;

    _logger.LogInformation("context created");

    var writerSessionRequest = new StartWriterSessionsRequest
    {
        ContextId = timeContext.Id,
        Descriptions = new[]
        {
            new WriterSessionDescription { ChannelName = channelA, Unit = unitA },
            new WriterSessionDescription { ChannelName = channelB, Unit = unitB }
        }
    };

    var sessions = (await _timeDataClient.StartWriterSessionsAsync(writerSessionRequest)).WriterSessionIds;

    _logger.LogInformation("write session started");

    var now = DateTime.UtcNow;

    var saveDatataRequest = new SaveChannelDataRequest
    {
        ChannelData = new[]
        {
            new ChannelData
            {
                WriterSessionId = sessions[channelA],
                Values = new []
                {
                    new TimeData { Time = now.AddSeconds(-5), Value = 1.0 },
                    new TimeData { Time = now.AddSeconds(-4), Value = 2.0 },
                    new TimeData { Time = now.AddSeconds(-3), Value = 3.0 },
                    new TimeData { Time = now.AddSeconds(-2), Value = 4.0 },
                    new TimeData { Time = now.AddSeconds(-1), Value = 5.0 }
                }
            },
            new ChannelData
            {
                WriterSessionId = sessions[channelB],
                Values = new [] {
                    new TimeData { Time = now.AddSeconds(-5), Value = 0 },
                    new TimeData { Time = now.AddSeconds(-4), Value = 2 },
                    new TimeData { Time = now.AddSeconds(-3), Value = 4 },
                    new TimeData { Time = now.AddSeconds(-2), Value = 6 },
                    new TimeData { Time = now.AddSeconds(-1), Value = 8 }
                }
            }
        }
    };
    await _timeDataClient.SaveChannelDataAsync(saveDatataRequest);
}
```

## Read Data channel

Implement the `ReadDataAsync` method in the `TimeDataClientService` class by copying the following code:

```C# title="C#" linenums="1"
public async Task<List<TimeDataChannel>> ReadDataAsync()
{
    var activeWell = await _businessesClient.GetActiveWellInfoAsync(new GetActiveWellInfoRequest());
    string wellboreId = activeWell.ActiveWell.ActiveWellbore.Id;

    _logger.LogInformation("Active Well with wellbore found");

    var contextRequest = new GetOrCreateWriterContextRequest
    {
        Producer = "DataSample",
        WellboreId = wellboreId,
        Metadata = new Dictionary<string, string>
        {
            { "Protocol", "protocol1" }
        }
    };

    var timeContext = (await _timeDataClient.GetOrCreateWriterContextAsync(contextRequest)).Context;

    var now = DateTime.UtcNow;

    var readRequest = new GetFromToRequest()
    {
        ContextId = timeContext.Id,
        Mnemonics = new string[] { channelA, channelB },
        Units = new string[] { unitA, unitB },
        UtcFrom = now.AddMinutes(-15.0),
        UtcTo = now,
        FilterType = FilterType.NO_FILTER
    };

    var timeDataLists = (await _timeDataClient.GetFromToAsync(readRequest)).TimeDataLists;

    var result = new List<TimeDataChannel>();
    if (timeDataLists != null)
    {
        foreach (TimeDataList list in timeDataLists)
        {
            var channelTimeData = new TimeDataChannel()
            {
                Mnemonic = list.MeasurementInfo.Mnemonic,
                Unit = list.MeasurementInfo.Unit,
                QuantityName = list.MeasurementInfo.QuantityName,
                Values = list.Values.Select(x => x.Value).ToArray(),
                TimeIndex = list.Values.Select(x => x.Time).ToArray()
            };
            result.Add(channelTimeData);
        }
        _logger.LogInformation("Getting data from channels in the DB completed");
    }

    return result;
}
```

## Test the read and write end-points in debug mode

To test the read & write methods above, we can run our plugin in debug mode within Visual Studio.

1. First take note of the port nb available in the property `HttpPort` of `Properties/launchSettings.json` file.

1. Launch the plugin in debug mode from Visual Studio (Press F5). You may need to accept the Firewall to let your process execute.

1. Copy the plugin manifest file, paste it in `C:\ProgramData\Schlumberger\Planck\PluginRegistry\` folder and rename into `Slb.Planck.Core."YourPluginName".manifest`
(make sure you have changed the extension `.json` to `.manifest`)

![Plugin manifest](./attachments/plugin-manifest.png)

1. Open your `C:\ProgramData\Schlumberger\Planck\PluginRegistry\Slb.Planck.Core."YourPluginName".manifest` in a Text editor and put `HttpPort` mentioned earlier (in this case `12390` port):

![Plugin manifest debug](./attachments/plugin-manifest-debug.png)

Restart both services `Slb.Planck.Core.ApiGetway.Service` and `Slb.Planck.Core.Identity.Service`.

![Windows services](./attachments/windows-services.png)

Launch your Swagger web client available at: `http://localhost:9301/swagger/ui/`.

From there you can test the 2 APIs: `HelloworldPlugin/helloworld/readTimeData` and `HelloworldPlugin/helloworld/writeTimeData`.

![Write Time Data](./attachments/channels-writetimedata.png)

![Read Time Data](./attachments/channels-readtimedata.png)

## Conclusion

In this tutorial, we have learned how to:

- Subscribe to a Data Channel using **TimeData** Service from a plugin
- Read Data Channel from a plugin
- Write Data Channel from a plugin
- Test it in local machine

For more detail about the data-channels concepts, go to [Here](https://slb1-swt.visualstudio.com/planck/_wiki/wikis/Developer.wiki/15820/use-timedata-service).
