# Plugin Architecture

![plugins](./attachments/drillops-ui.png)

A **DrillOps-Rig plugin** is a self contained bundle (front + back end) that brings additional workflows to the standard DrillOps platform.

It has access to all DrillOps edge services provided by the platform:

- User Mangement.
- Time Depth Storage.
- Events & Alarm system.
- Logging mechanism.
- ...

Plugin native languages are C# & Typescript/Angular, with the capability to interface with other languages like Python.

For more information about plugins have a look into the [Extensibility](../../Extensibility/introduction.md) section.
