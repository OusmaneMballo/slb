# Events

## Overview

One of the ways that services communicate with each other is events (publish/subscribe pattern). Within DrillOps, we use [RabbitMQ](https://www.rabbitmq.com/) for this purpose. There are two main scenarios from a clients perspective that we support today.

1. The publisher and the subscriber both have access to the RabbitMQ server. This is the main use case where a service publishes an event, and another service (usually running on the same host) subscribes to the event. This is how all of the backend services/plugins send events to each other.

1. The subscriber does not have access to the RabbitMQ server. An example of this would be a web browser running on a client device that wants to receive events so that it can dynamically update the UI. In order to satisfy this use case, we have a service (ApiGateway) that has the capability to forward events from RabbitMQ to clients through websockets. It uses [SignalR Core](https://learn.microsoft.com/en-us/aspnet/core/signalr/introduction?view=aspnetcore-8.0) under the hood to accomplish this.

There are two types of events in the system.

1. Global events - events that are sent to all clients. The payload of the event doesn't change from client to client. An example of this type of event would be the `WellChangedEvent`.
2. Custom events - are events that are customized for each client. An example would be TimeData subscriptions where each client can request data for a different channel. All clients would subscribe to the same event type (`TimeData.OnNewValues`), but the event payload would be different for each client. Each client would receive only the data for the channels they subscribed for.

## Events through RabbitMQ

In order to interact with events from RabbitMQ, you have to use the Messaging library (`Slb.Planck.Core.Messaging.Library`). This library is a wrapper around the RabbitMQ .NET client library. The `IBusConnection` interface contains methods that allows you to publish and subscribe to events.

## Global Events

Subscribing to a global event

```cs
IBusConnection.Subscribe<MyEvent>((e) => {
  // handle event
});
```

Publishing a global event

```cs
IBusConnection.Publish(new MyEvent());
```

## Custom Events

Subscribing to a custom event

```cs
// create a new subscription ID.
var subscriptionId = Guid.NewGuid().ToString();

// subscribe to the event on the bus for the specific subscriptionId
IBusConnection.SubscribeTopic<MyEvent>(subscriptionId, (e) => {
  // handle event
});

// make RPC call to create the subscription. This call will create AND start the subscription.
// it is important to listen on the bus before doing this so you don't miss any events.
_serviceClient.Subscribe(new SubscribeRequest {
    SubscriptionId = subscriptionId,
    ... // other parameters
});

// make RPC call to stop subscription when you're done
_serviceClient.Unsubscribe(new UnsubscribeRequest {
    SubscriptionId = subscriptionId
});
```

Publishing a custom event

```cs
IBusConnection.PublishTopic(new MyEvent(), subscriptionId);
```

**NOTE:**
If you are a producer of a custom event, make sure to call the [SetNotDeliveredHandler](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/core-application-library/src/Slb.Planck.Core.Messaging.Abstractions.Library/IBusConnection.cs&version=GBmaster&_a=contents) method to ensure dead subscriptions are cleaned up.

## Events through SignalR

In order to support events for external clients (i.e., browsers) that don't have access to the RabbitMQ server, The ApiGateway service provides access to events through websockets (SignalR Core). The ApiGateway service:

- Only supports one-way communications, from the server to the client. It does not support the client making calls to the server.
- Does not compile separate SignalR hubs for each service like the legace ApiHub did. Instead, it exposes a single hub that handles events for all backend services.
- Does not support unit conversion. So if the client needs an event that has unit converted data, it needs to be done by the service/plugin before publishing the event.

The following diagram represents the message flow.

![overview](./attachments/events/overview.svg)

### Global Events

The following diagram demonstrates workflow of global events:

![global events](./attachments/events/global-events.svg)

In order to subscribe to a global event, you need to provide the full name of event (message) type.
Subscribing to global event (typescript):

```ts
this.signalRCoreHub
    .fromEvent$<{taskList: List}>("Slb.Planck.Todo.Messages.TaskListChangedEvent")
    .subscribe((message) => {
        //todo: handle message here
    });
```

Raising a global event is as simple as publishing a message with the same type to the bus.

```cs
public class EventPublisher
{
    private readonly IBusConnection _bus;

    public EventPublisher(IBusConnection bus)
    {
        _bus = bus;
    }
 
    public void PublishEvent(Slb.Planck.Todo.Messages.TaskListChangedEvent dto)
    {
        _bus.Publish(dto);
    }
}
```

### Custom Events

For this type of messaging, you will need a unique subscription ID (GUID). One way to generate such an ID is by using the [uuid](https://www.npmjs.com/package/uuid) p package on the client side. After subscribing to the ApiGateway SignalR hub, you must initiate the subscription using the REST API provided by your service.

Optionally, subscription can be modified, for example changing unit conversion.

In addition to unsubscribing from the SignalR hub, you also need to inform your service to completely stop messaging.

The following [diagram](./attachments/events/custom-events.drawio) demonstrates workflow of custom events:

![custom events](./attachments/events/custom-events.svg)

Subscribing to custom event (typescript):

```ts
  private readonly _componentSubscriptionId: string = uuidv1();

   this.signalRCoreHub
      .fromEventBySubscriptionId$<{ taskItem: Task }>("Slb.Planck.Todo.Messages.TaskChangedEvent", this._componentSubscriptionId)
      .subscribe((message) => {
        // handle message
      });
    
    //call api to start subscription
     this.taskService.createTaskNotification({ 
        subscriptionId: this._componentSubscriptionId, 
        parameters:{ /* subscription params */ }
    });
```

Publishing custom event:

```cs
public class EventPublisher
{
    private readonly IBusConnection _bus;

    public EventPublisher(IBusConnection bus)
    {
        _bus = bus;
    }
 
    public void PublishEvent(Slb.Planck.Todo.Messages.TaskListChangedEvent dto, string subscriptionId)
    {
        _bus.PublishTopic(dto, subscriptionId);
    }
}
```

## Unit conversion

ApiGateway does not provide support for unit conversion. This task should be handled by the serivce/plugin. It is important to note that not all consumers require unit conversion. Services expect events from other services to be in storage units (in SI, not unit converted). However, the UI expects events to be in Display Units. In such cases, the service should publish two different events, one without unit conversion (for other services), and one with unit conversion (for the UI).

Here is an example of how to publish an event with and without unit conversion.

```cs
public class DownlinkPublisher : IDownlinkPublisher
{
    private readonly IBusConnection _bus;
    private readonly IEventService _events;
    private readonly IDownlinkViewModelAdapter _viewModelAdapter;    
    private readonly IMessageUnitConverter _messageUnitConverter;

    public DownlinkPublisher(IBusConnection bus, IEventService events, IMessageUnitConverter messageUnitConverter)
    {
        _bus = bus;
        _events = events;
        _messageUnitConverter = messageUnitConverter;
    }

    public void Initialize()
    {
        // anytime we get this internal .net event, publish two events to the bus.
        // One without unit conversion, and one with unit conversion.
        _events.DownlinkRequestedEvent += (_, response) =>
        {
            // note that these are two different event types
            PublishEvent(new DownlinkRequestedEventResponse { ... });
            PublishUiEvent(new DownlinkV2.Messages.Events.Ui.DownlinkRequestedEventResponse { ... });
        };        
    }

    private void PublishEvent<T>(T o) where T : class
    {
        _bus.Publish<T>(o);
    }

    private void PublishUiEvent<T>(T o) where T : class
    {
        var dto = o;
        if (_messageUnitConverter.NeedsConversion(o))
        {
            // copy the object so the original reference wont get modified
            dto = JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(o));
            _messageUnitConverter.ConvertFromSIToDisplay(dto);
        }

        _bus.Publish<T>(dto);
    }
}
```
