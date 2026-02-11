# APIs

## Overview

An API (Application Programming Interface) is a way for different software components to interact with each other. Two widely used approaches for developing APIs are the "code-first" approach and the "design-first" approach. The code-first approach, as the name indicates, requires the developer to write the code first, which in the case of a REST API, would mean the web api controller and associated model classes. Then various tools are used to generate documentation and client libraries for different languages to interact with the API. The "design-first" approach requires the developer to write a detailed description of the API using an Interface Definition Language (IDL) in the form of a specification document. Some examples of IDLs include OpenAPI, RAML, RSDL, and Smithy. Once the spec is created, various tools are used to automatically generate the code (e.g., controllers, models, client libraries) using the spec as input. Within DrillOps, we have adopted the "code-first" approach to API development.

Within DrillOps, every API is:

- Defined and owned by a team (e.g., core, etude, automation)
- Implemented by one or more services/plugins
  - Some APIs are designed to only be implemented by one service. For example, the `businesses` API which provides "well/wellbore" info should only be implemented by the businesses service.
  - Some APIs are designed to be implemented by multiple services/plugins. For example, the `AutoDownlink` API will be implemented by many plugins (e.g., DrillLink, FlowBypass, DrillOps Automation) that provide automated downlinking capabilities.
- Consumed by one or more clients (e.g., DrillOps UI, other services/plugins)

## How we used to do it

### Defining APIs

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

### RPC Routing

Currently, the ApiGateway supports 2 main ways to access APIs:

- A request to `http://localhost/api/{interfaceId}/{methodName}` would get translated by the gateway to `http://localhost:{servicePort}/api/{interfaceId}/{methodName}`
  - In the case where there are 2 services/plugins implementing the same interface, this call would return a 404.
- A request to `http://localhost/api/{serviceId}/{interfaceId}/{methodName}` would get translated by the gateway to `http://localhost:{servicePort}/api/{interfaceId}/{methodName}`

### Limitations with the old design

- Custom IDL doesn’t follow any industry standard, therefore all tooling (e.g., documentation, client code generation) must be built in-house making it hard to sustain long term.​
- As we add new functionality such as API authorization, we have to continue to modify the custom IDL and the custom tooling.
- There is no clear versioning strategy for an interface. Today, we change interfaces as needed, and if there is a breaking change, we just fix all consumers. Since most of the consumers are 1st party (owned by teams within DrillOps), this has been acceptable so far. This won't be sustainable in the long term as 2nd and 3rd party plugin developers are going to expect some level of stability on the interface/contract. This will be even more difficult to manage once 2nd/3rd party plugins move out of the mono-repo.​
- Generating C#/Typescript clients to interact with the API is a manual process which leads to lots of duplicated inconsistent code.
- `AutoSpec.FromInterface<>()` doesn't work when you have multiple services that implement the same API. The discovery library is unable to resolve the service endpoint solely based on interface due to ambiguity.
- Calls that go through the ApiGateway that specify the interface only works when there is only one service that implements the interface. When a second plugin that implements the same interface is installed, the original route no longer works and returns a 404.

## What's changing (Starting June 2023)

We are introducing many changes to how we define, implement, and consume APIs. The sections below will go into more details. A [demo API](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/api-demo-v1) has been created to aid in creating new APIs and also to help migrate existing APIs. We also created some [C#](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/demo-api-samples/src) and [Typescript](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/demo-api-samples/web) samples showing how to use the new APIs.

### Proposed Timeline

Phase 1 (Q4 2023):

- Create OpenAPI based client libraries for all APIs
- Mark RPC related code in IBusConnection as obsolete.

Phase 2 (Q2 2024):

- Consume new client libraries in all services / plugins
- Remove legacy RabbitMQ bus responders from all services

Phase 3 (Q3 2024):

- Remove deprecated RPC methods from IBusConnection interface.
- Upgrade Messaging Library to use latest RabbitMQ .Net Client library

### Defining APIs

Going forward, all APIs will:

- Be defined using the OpenAPI Specification (OAS) 3.0. The OAS file will be the source of truth for a given API, not the C# interface. The previous pattern of defining an API with the C# interface in the `Messages` library will be deprecated. Following standards such as OAS enables us to reuse [existing tools](https://openapi.tools/).
- Don't have to only use HTTP POST as we did in the past. You can make your API as RESTful as you want and use the other verbs (e.g., GET, POST, PUT).
- Use [NSwag](https://github.com/RicoSuter/NSwag) to auto generate the OpenAPI spec file. NSwag will then be used to auto generate C# and Typescript client libraries. We can then stop manually creating C# client classes, and stop using the `web-core-typescript-generator` to generate typescript models. In the future, if we need to support other languages (i.e, python plugins), we can easily generate client libraries for an API using only the OAS file as input.
- Include `Slb.Planck.Apis.Client.SourceGen` Nuget package to auto generate an API class that includes both RPC and Events.  This will wrap RPC calls as well as implement the `BusEventSubscriber<MyObjectChangedEvent>` backing functionality.
    ```cs
    public interface IMyApiClient : IMyApiRpcClient
    {
        event EventHandler<MyObjectChangedEvent> MyObjectChangedEvent;
    }
    ``` 
- Use URL versioning and follow a strict versioning strategy. Example: `http://localhost/api/v1/businesses/getActiveWellInfo`. Introducing breaking changes to a stable/commercial API will not be allowed. If breaking changes need to be introduced, please create a new version of the API, ask consumers to adopt the new version, and obsolete the older version. Versioning APIs will provide stability for API consumers, and will enable more strucutred API obsolescence.
- Use the namespace `Slb.Planck.Apis.*`. We will no longer put team names (`Core` vs. `Acquisition`, etc.) in the namespace. Example: instead of naming the businesses client library: `Slb.Planck.Core.Businesses.Client.Library`, we will name it `Slb.Planck.Apis.Businesses.Client`. From Microsoft namespace naming guidelines:
  >  DO NOT use organizational hierarchies as the basis for names in namespace hierarchies, because group names within corporations tend to be short-lived. Organize the hierarchy of namespaces around groups of related technologies.
- Reside in a folder within the monorepo following the naming convention: `api-name-vX`. Examples: `api-businesses-v1`, `api-downlink-v2`. Each version of an API will get it's own folder in the monorepo. NOTE: see [FAQ](#faq) section for more details on if you should move your API into a separate solution.
- Use the newly introduced [apiVersion](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/api-demo-v1/info.json&version=GBmaster&line=6&lineEnd=6&lineStartColumn=4&lineEndColumn=14&lineStyle=plain&_a=contents) property defined in the `info.json` file. Once the `apiVersion` property is set to a value, it should never be changed. The value of `apiVersion` should match the version in the folder name. For example: if the folder is called `api-downlink-v2`, then the `apiVersion` in `info.json` should be: `"apiVersion": "2"`. One exception to this rule is when migrating an existing API (details [below](#migration-notes)). The version property should follow the pattern: `{{release}}.{{apiVersion}}.X`.
- Will have the following C# projects in the API solution
  - `MyApi.V1.csproj` - contains the Controller base class which will be used by all services that implement this API.
  - `MyApi.V1.Messages.csproj` - contains all models related to RPC, Events, Rig/Town communication.
    - NOTE: The `MyApi.V1` and `MyApi.V1.Messages` projects have the version number in their assembly names because it is possible for a service to implement 2 versions of the same API. For example, TimeData service temporarily implements both `TimeData.V1` and `TimeData.V2` (references both nuget packages) until all clients move to the version 2 of the API.
  - `MyApi.OpenApi` - when this project builds, it auto generates the OpenApi specification file from a controller that derives from the base controller defined in `MyApi.V1.csproj`.
  - `MyApi.Client` - auto generates the C# http client class using the OAS file generated by the `MyApi.OpenApi` project.
    - The client project should have a "build order dependency" (configurable in Visual Studio) on the `MyApi.OpenApi` project since it expects the OAS file to already exist.
    - If you have 2 versions of an API (`api-myapi-v1` and `api-myapi-v2`), make sure that the client project has the same assembly/package name (in this example `Slb.Planck.Apis.MyApi.Client`). This is so that consumers can reference a single client library nuget package, and updating to the newly released version of your API will be just updating the package to the latest (and fixing breaking changes).
    - If the API also includes events, you will have to manually create an additional event client that combines both RPC and events. Don't add events to the auto generated client interface/class since there are use cases where a client wants to use RPC, but not events since they don't have access to the RabbitMQ bus. See the demo api sample for implementation details.
- Provide a Typescript (Angular) client library if the API will be consumed by the UI.
  - Copy `demo-api-v1` project, keep existing strucutre and modify names and target path to open api spec.
  - Alternative way is to generate library using angular cli: `ng generate library my-lib`, for more details see [Creating libraries](https://angular.io/guide/creating-libraries).
    - once empty project has been generated, install `nswag` package and add `generate` script to the `scripts` section of the `package.json`. Use the following format: 
  "nswag openapi2tsclient /input:`PATH_TO_OPEN_API_SPEC` /output:`PATH_TO_GENERATED_CLIENT` /template:angular /InjectionTokenType:InjectionToken /BaseUrlTokenName:`YOUR_API_NAME`_BASE_URL"
    - add `build:web-plugin:prod` script as shown below. It is used by pipeline to generate the client and build the package.
      ```json
      "scripts": {
        "generate": "nswag openapi2tsclient /input:./../src/openapi/Businesses.v1.json /output:./projects/businesses-client/src/lib/businesses-client.generated.ts /template:angular /InjectionTokenType:InjectionToken /BaseUrlTokenName:BUSINESSES_API_BASE_URL",
        "build:web-plugin:prod":"npm run generate && npm run build",
      }
      ```
    - add export of the generated client to `public-api.ts` file of the library project.
    - use the following package naming convention: @slb-planck/`package-name` (e.g. `@slb-planck/businesses-client`).

### Implementing APIs

A service can implement/host multiple APIs. Each API you implement would just be another controller in your service. In order to implement an API, you need to:

- Add a nuget reference to the API (e.g., `Slb.Planck.Apis.MyApi.V1`)
- Create a new controller, and inherit it from the base controller defined in the nuget package
  - NOTE: You don't have to specify any routes in your controller since it is already specified in the base controller.

[Sample](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/demo-api-samples/src/Sample.ApiImplementer/Controllers/DemoV1Controller.cs)

### Consuming APIs

Both C# and Typescript client libraries will be created for every API. So as a client, you just have to reference the correct package, and use the predefined client classes for RPC and events.

C# clients:

- Add a nuget reference to the client library for the API you want to access (i.e., `Slb.Planck.Apis.Businesses.Client`). All DrillOps APIs will be in the namespace `Slb.Planck.Apis.*`.
- Register the client class in the DI container:

  ```cs
  services.AddPlanckHttpClient<IBusinessesClient, BusinessesClient>("businesses");
  ```

  - This line of code is saying: "I want to interact with the `BusinessesV1` API that is hosted by the service with ID of `businesses`".
  - In this example, `AddPlanckHttpClient()` is an extension method that will register the class as a singleton, and also add all of the planck outbound middleware such as adding `caller`, `proc`, `correlation` to the request header.
  - You also have to specify the service ID, in this example `businesses`. This ID can either be found in the `PlanckConfiguration.json` file for native services, or in the manifest file for a plugin.
- Add `IBusinessesClient` as a constructor dependency to any class, and use it.
- [Sample](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/demo-api-samples/src/Sample.ApiConsumer/Program.cs)

Typescript Clients

- Install a package with the client library for the API you want to access (i.e. `@slb-planck\businesses-client`).
- Import client and base url injection token in your module. e.g.
  ```ts
  @NgModule({
    providers: [
      BusinessesClient,
      { provide: BUSINESSES_API_BASE_URL, useValue: "/apis/businesses" }
    ]
  })
  ``` 
- Client is ready to use through dependency injection.
  ```ts
  constructor(
    private businessesClient: BusinessesClient,
  ) { }
  ```

### RPC Routing

ApiGateway and Nginx has been modified to support a new routing pattern: `http://drillops.rig/apis/{serviceId}/{path}`.

- The gateway will convert `http://drillops.rig/apis/{serviceId}/{path}` to `http://drillops.rig:{servicePort}/{path}`.
- `{serviceId}` refers to the unique id of a service/plugin. For a native service, you can find the ID from the `PlanckConfiguration.json` file (`name` property). For a plugin, you can find the ID from the plugin's `manifest.json` file (`id` property).
- Anything you put in the `{path}` (including query strings) will be proxied directly to the underlying service as is.
- The new `apis` endpoint will support the following HTTP verbs: `GET`, `POST`, `PUT`, `DELETE`, and `PATCH`.
- NOTE: In the route, `api` has changed to `apis`. The old routing will continue to work until we move all clients to use the new URL.

Advantages:

- Today, services hosted on the same machine or VM (i.e., `apps-pi`) talk to each other directly (`http://localhost:9359/api/timedata/save`). They don't go through the ApiGateway. Services running on a different machine (i.e., UI, Sensu apps) talk to the services through the ApiGateway (`http://drillops.rig/api/timedata/save`). With the addition of api versioning and the new possibility of multiple services implementing the same API, we need a new mechanism to enable consistent url routing inside and outside the ApiGateway.
  - Services will implement an API and listen to routes that look like: `{baseUrl}/api/v1/timedata/save`
  - The client libraries that are auto generated for a given API will make calls to this url.
  - Using the new ApiGateway routing pattern, the caller of an API can decide what the `{baseUrl}` is going to be. If you are calling from inside the ApiGateway, the `{baseUrl}` would be: `http://localhost:9359`. If you are calling from outside the ApiGateway, the `{baseUrl}` would be `https://drillops.rig/apis/timedata`.
  - The auto generated C# and Typescript clients can be used without any modification in both scenarios.
- ApiGateway is much simpler since it doesn't have to lookup the underlying api route from the plugin's manifest file.
- The Gateway used to assume all underlying api calls start with the prefix `api` (e.g., `api/timedata/save`). If the underlying service didn't follow this pattern, the routing would fail. With this change, the underlying service is free to define it's own routing pattern.

### Events

There wont be any changes to how you publish/subscribe to events. Both global and custom events will continue to be supported through the `IBusConnection` interface. However, all of the RPC related methods on the `IBusConnection` such as `Request<TReq, TRes>()` and `Respond<TReq, TRes>()` will be deprecated. The `IMessenger` interface will also be deprecated and will be replaced with the newly created API client libraries.

Referencing `Slb.Planck.Apis.Client.SourceGen` Nuget package on the `MyApi.Client` and defining the interface with EventHandlers will auto generate a class with both the RPC calls and Event logic included.

Most APIs have a combination of both RPC and Events. Even though the OpenAPI spec only deals with REST APIs, there is a way to inject event models into the OAS json file ([Example](https://dev.azure.com/slb1-swt/Planck/_git/planck/pullrequest/395463?_a=files&path=/api-demo-v1/src/Demo.OpenApi/Program.cs)). Those event models will then exist in the auto generated client libraries and can be consumed by clients such as the UI.

## Migrating existing APIs

In general, follow the rules in the [Defining APIs](#defining-apis) section.

1. Identify if you need to move the API into its own solution/folder in the monorepo (separated from the service solution). See [FAQ](#faq) section for more details.
1. Follow the example of `api-demo-v1`. Create the new API projects following the new naming conventions (`Slb.Planck.Apis.*`). NOTE: If you already have an existing `.Messages` project, DON'T rename it to follow the new naming convention because it will cause a breaking change.
1. In the service solution, add a nuget reference to the API project (i.e., `Slb.Planck.Apis.Businesses.V1`).
1. Go to the controller, and change the controller to inherit from the base controller defined in the nuget package.
1. Change all controller methods to override from the base controller and remove all hard coded routes since the routes for each method is already defined in the base controller. In order to allow backwards compatibility, you need to keep both the base route and the new versioned route at the top controller level [Example](https://dev.azure.com/slb1-swt/Planck/_git/planck/pullrequest/395769?_a=files&path=/core-businesses-service/src/Businesses.Service/Controllers/BusinessesController.cs).

### Migration Notes

For now, we will consider all existing APIs to be version 1. This means that the `apiVersion` in `info.json` should be `1` for most APIs. There is one exception to this rule: There are many existing `.Messages` libraries that are already greater than `1`. So if you set the version to `{{release}}.{{apiVersion}}.X`, and `apiVersion` is `1`, you wont get a new package generated for the `.Messages` library, since the latest version of the library is already greater than that version. In these cases do the following:

- Set `apiVersion` in `info.json` to match current "major" version. Example: If the current version of `Businesses.Messages` is `{{release}}.10.23`, set `apiVersion` to `10`, and set version to `{{release}}.{{apiVersion}}.24`. [Example](https://dev.azure.com/slb1-swt/Planck/_git/planck/pullrequest/397097?_a=files&path=/api-businesses-v1/info.json)
- In the short term, this will be a known issue. For example, if `apiVersion` was set to `13`, then a client library targeting version `1` of an API would have a nuget package version of `30.13.X` instead of `30.1.X`.
- To fix this issue for the long term, when we branch for the next release, we will apply a one-time fix. We will go back and set the `apiVersion` property in all `info.json` files to `1`. This issue would then be resolved on the next build of the API. For example, on the next build the latest version of the package would go from `30.13.X` to `31.1.X`. The major version of the package (`1`) would then match the `apiVersion` property.

## Naming Convention

When you create an OpenAPI interface (i.e. OpcUa) there should have 3 main projects:

- `OpcUa.V1`: referenced by the server.
- `OpcUa.V1.Messages`: referenced by both the server and client (you normally don't have to reference it directly since both the OpcUa.V1 and OpcUa.Client have a reference to it).
- `OpcUa.Client`: referenced by the client.

Why does the `OpcUa.V1` and `OpcUa.V1.Messages` have the version (`V1`) in the project name?

Imagine you start with version 1 of the OpcUA Api, and the server implements it. This means that the server has a nuget reference to `OpcUa.V1` and `OpcUa.V1.Messages` and you have a controller that inherits from the base controller defined in `OpcUa.V1`. At some point, you want to introduce a new version of the API that might look completely different than `V1`. At that time, you would create `OpcUa.V2` and `OpcUa.V2.Messages` and reference that in your server, and implement the new controller. In order to do this, you would keep the existing nuget references to `V1` and `V1.Messages`, and add a new reference to `OpcUa.V2` and `OpcUa.V2.Messages` on the server side. Whenever all of your clients have switched over to the `V2` API, you can drop support for the old version of the API by simply removing the `V1` references from the server.

Why should the `OpcUa.Client` not have `V1` in the name?

From a clients perspective, they are only going to use one specific version of your API at a time. They shouldn't use both V1 and V2 since the implementations of the 2 version of the API could be drastically different between the 2 major versions.

So if the client wants to interact with the `V1` version of your API, they would add a nuget reference to `OpcUa.Client` version `{release}.1.*`. Whenever they want to switch to use the `V2` version of your API, they would upgrade their nuget reference to `{release}.2.*`. Moving from one version of the API to another is a breaking change, so the client is expected to fix their code (adjust namespaces / call new APIs, etc.). This is similar to how most nuget packages (RabbitMq.Client, etc.) work. Only difference being we don't follow semantic versioning. So we use `{release}.{apiVersion}.*`, where:

- {release}: doesn't matter (will change every time we do a DrillOps RD)
- {apiVersion}: Major version of the API. This number should only change when you are introducing a new version of the API (that includes breaking changes).
- *: Doesn't matter. It's just a build number to ensure we create new packages on every change.

## FAQ

- Should I define the API in its own folder in the monorepo separate from my service/plugin solution?
  - YES: If there are other teams/services/plugins (outside of your ownership) consuming your APIs. An example would be a "core" service like `TimeData` or `Downlink` service. In such cases, you should follow strict API versioning and avoid breaking changes. The solution to major breaking changes is to introduce a new version of your API (another api folder in the monorepo).
  - YES: If it's an API that will have multiple implementers (e.g., `AutoDownlink`, `DownholeTool`).
  - NO: If the API will only be consumed by your service/plugin. You should still consider use the `apiVersion` property in the `info.json` to version your plugin.
- What is considered a breaking change to an API?
  - Removing or Renaming methods, models, or properties is a breaking change to both implementers and consumers of the API.
  - Adding a new method to the interface is a breaking change for implementers, but not a breaking change for consumers.
- The "major" version of my `.Messages` library is already greater than my `{{apiVersion}}`. What do I do?
  - Refer to the [notes section](#migration-notes) of how to migrate existing apis.
- What's happening with the `web-core-typscript-generator`?
  - The `web-core-typescript-generator` will be deprecated once we create client libraries for all of the APIs. RPC will be supported through the typescript client libraries, and events will be supported through the SignalR Core service provided by the UI Shell.
