# Apis use case

## Defining APIs

APIs are defined using a custom Interface Definition Language (IDL) which makes use of C# interfaces that are decorated with custom C# attributes. This C# interface is the source of truth for the API. The C# interface is defined in the `.Messages` nuget package, and is made available for implementers and consumers.

```cs
[Interface(Name="myInterface")] // <-- custom attribute
public interface IMyApi
{
    [Rpc(Method = HttpMethod.Post, Path = "api/myInterface/myMethod")] // <-- custom attribute
    MyMethodResponse MyMethod(MyMethodRequest request);
}
```

Note: Events that are associated with this API are not captured anywhere.

### Implementing APIs

Services that want to implement the API have a nuget reference to the API's Messages library. The web api controller is then made to implement the C# interface.

```cs
[Route("api/myInterface")] // <-- have to ensure routes matches interface definition
[ApiController]
public class AutoDownlinkController : ControllerBase, IMyApi // <-- implements the API interface
{
  [HttpPost("myMethod")]
  public MyMethodResponse MyMethod(MyMethodRequest request)
  {
  }
}
```

### Consuming APIs

APIs usually comprise of both RPC and events. In order to listen to an event produced by another service, you would use `IBusConnection.Subscribe<Event>(e => { ... })`.

In order to make an outbound RPC to an API, you would use `IBusConnection.Request<Request, Response>(...)`.

When configuring the `IBusConnection`, if you pass in the optional `BusConnectionFactory.WebOptions` and specify the interface you want to call in the `InterfaceSpecifications` array, then when you do `bus.Request<MyMethodRequest, MyMethodResponse>(...)`, the call will go through http. If the `AutoSpec.FromInterface()` line is not added, the call will go through the RabbitMQ bus.

```cs
services.AddSingleton(provider =>
{
  var webOptions = new BusConnectionFactory.WebOptions
  {
    InterfaceSpecifications = new[]
    {
      // rpc will go through http if this line is added
      // otherwise, it'll go through the RabbitMQ bus
      AutoSpec.FromInterface<IMyApi>()
    },
  };

  return BusConnectionFactory.Create(..., webOptions, ...);
});
```