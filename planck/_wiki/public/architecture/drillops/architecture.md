# DrillOps Architecture

![DrillOps Rig](./attachments/drillops-rig-0.png)

The software architecture of DrillOps has evolved quite a bit since its inception and continues to evolve as the product matures. The purpose of this article is to serve as an "index" page to link to other articles that explains the high level framework elements of the DrillOps software.

- [APIs](apis.md) - how APIs are defined, implemented, and consumed
- [RPC](rpc.md) - how services communicate with each other over REST APIs
- [Events](events.md) - how services on the same machine publish and subscribe to events, and how external clients subscribe to events.
- [Reverse Proxy](reverse-proxy.md) - how external http requests get routed to internal services
- [User Authentication](user-authentication.md) - how users are able to login through the DrillOps UI, and details around various supported authentication flows
- [UI Feature Management](feature-management.md) - how we determine which UI elements (e.g., pages, buttons) to show/hide based on user permissions
- [Logging](logging.md) - how services generate log messages used for debugging
- [Framework Services](framework-services.md) - main services provided by DrillOps framework
- [CI/CD Pipelines](../pipeline/pipelines.md) - CI/CD workflows that enable building, testing, and deployment
- [Plugins](../plugin/plugin-architecture.md) - how to extend DrillOps platform with plugins
