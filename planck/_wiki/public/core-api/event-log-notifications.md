# How to add notification with EventLog APIs

New EventLog APIs are exposed in message bus and API Hub to support notification requirement. Other services can write events which they want to notify the clients to EventLog, and the front-end retrieved the events and show them as notification.

## Notes

1. Five new message bus/API hub APIs are included in the EventLog service, their usage can be found in swagger. The corresponding message library that defines the request/response is EventLog Message.

    - To add events to sources you will need to either create a new source through FindOrCreateSource or retrieve existing ones by their internal name through GetSource.  If the source you are trying to create already existed but has different module or monitorable type the request will be rejected, if you are only providing a different display name, the existed one will be updated. Then you need to create event objects that included the source, call AddEvents and pass the array of events you want to add as request parameter.
    - To get historical event, GetEventsFromTo retrieves all events for all sources in the given time period. GetLastEvent retrieves a list of last events for each source.
    - A property bag, which is a dictionary,  is included in the event object. It can be random messages that other services decide to be important or the messages helps the front end 's interpretation. It may contains authentication information as well in the future.
    - Each event object has an unique Guid. If the id is not specified during creation, a new one will be automatically generated. It contains the information about its severity, source, date time, description and the property bag.

        ![ ](./attachments/eventlog-1.png)

1. Clients can also subscribe to events. The EventLog service publishes 2 **SignalR** notification events:

    - `AlarmsChangedEvent` is published when an alarm is started or stopped using `StartAlarm` or `StopAlarm` apis.
    - `EventsAddedEvent` is published when events are added using `AddEvents` api.
