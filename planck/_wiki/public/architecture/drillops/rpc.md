# RPC

A Remote Procedure Call (RPC) is when a service invokes a "function" on another service. Internally, we often call this type of messaging "request/response". In DrillOps, RPC is currently accomplished by HTTP calls via REST APIs.

## Routing

There are two main scenarios to consider when messaging between services.

1. Both the client and the server are on the same machine. This is the typical scenario for service to service communication since all of the services/plugins run on the same machine (i.e., `apps-pi`, laversab) today. In this case, since both the client and the server are on the same machine, the client can send a direct http request to the server using its port (`http://127.0.0.1:{port}/api/v1/myApi/myMethod`). Note that RPCs within the same host does not go through `https`. The client can find the port of the server using the `IDiscoveryClient` (`Slb.Planck.Discovery.Library`).

1. The client and the server are on two different machines. An example of this would be a browser running on a client device that wants to make calls to a backend service. None of the ports of the backend services are exposed publicly. Since the client doesn't know the port that the service is listening on (and since its not open), all API calls to backend services should be sent through the reverse proxy, in our case nginx. The call stack would look like: `client --> nginx --> ApiGateway --> service`. For example, if the client makes a request to: `https://drillops.rig/apis/businesses/api/v1/businesses/getActiveWellInfo`, the call stack would look like:

   - client: makes the http request
   - nginx
     - receives the request
     - has a rule that says to proxy any requests to `https://drillops.rig/apis` to `ApiGateway/apis`
     - forwards the request to ApiGateway service
   - ApiGateway service
     - recieves the request
     - has a rule that sees the url `/apis/businesses/api/v1/businesses/getActiveWellInfo` as `apis/{serviceId}/{path}`, where `{serviceId}` is `businesses`, and `{path}` is the remainder of the url. 
     - It uses the discovery library to find the base address of the service with ID matching `businesses` which turns out to be `http://127.0.0.1:9315`
     - Forms a new url with pattern `{baseAddress}/{path}`. In this case, it would be: `http://127.0.0.1:9315/api/v1/businesses/getActiveWellInfo`
     - sends the request to the new url (businesses service)
   - Businesses service
     - receives the requests, processes it, and returns the response
   - response flows all the way back to the client

## Service Discovery

When both the client and the server are running on the same machine, the client has to know the port of the server in order to send requests to it. The client would use the `IDiscoveryClient.GetBaseAddress(string serviceId)` (`Slb.Planck.Discovery.Library`) to discover the base address of the server. For API calls coming from external clients, the `ApiGateway` service uses the same library to resolve the base address from `{serviceId}`.

## Middleware

There are various [middleware](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/core-application-library/src/Application.Hosting.Library/Middleware) that has been introduced to help with RPC.

- exception handling: middleware to catch and log failures.
- correlation / tracing: extracts correlation & trace information from incoming request and begins a scope.
- request logging: logs every time a request comes in to the service (optionally includes the request/response objects).
