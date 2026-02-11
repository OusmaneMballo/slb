# Plugin Introduction

This documentation is to aid developers in building plugins for DrillOps. Plugins can be tested by uploading/enabling them in the DrillOps Plugins UI. The plugins UI is hosted at <https://drillops.rig/setup/resources/plugins>.

## Plugin Package Structure

A DrillOps plugin package is a zip file with the extension `.plx` that has the following Structure:

```txt
plugin.plx
│─── manifest.json
│
│─── backend-assemblies.dll
│
└─── ui
     │─── frontend-typescript.js

```

## Plugin Manifest

The plugin manifest file describes the plugin, it's capabilities, and its dependencies.

```json
{
  "schemaVersion": "2",
  "id": "slb-sample-DemoPlugin",
  "name": "Demo",
  "version": "1.0.0",
  "description": "Demo Plugin",
  "icon": "data:image/png;base64,iVBORw0KGgoAAAANSUhEUg...",
  "defines": [],
  "implements": [],
  "entryPoint": "Slb.Planck.Demo.Plugin.exe"
}
```

For details about the manifest file you can see [here](../how-to/plugin-manifest.md)

## API

The plugin is a self hosted executable. When the plugin is enabled in DrillOps, the plugin executable is launched by `Slb.Planck.Core.Identity` process. There are many APIs provided to the plugin by the host which are defined in the package: `Slb.Planck.Extensibility.Abstractions.Library`.

- `ILogger` - enables the plugin to log messages using the DrillOps logger. To use `ILogger`, reference the `Slb.Planck.Core.Logging.Abstractions.Library` nuget package. This service is already injected into the DI framework by the extension host.
  - Usage Example:

    ```cs
    public class HostedService : IHostedService
    {
        private readonly ILogger _logger;
        
        public HostedService(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));            
        }
    }
    ```

- `IMessenger` - Provides capability to send messages to other plugins/services. In order to send messages, add a nuget reference to the `.Messages` package of the service you want to communicate with.
  - Usage Example: Reference `Slb.Planck.Core.TimeData.Messages.Library` nuget package. Then send a message: `_messenger.Request<GetFromToRequest, GetFromToResponse>
    (...)`.

## Getting Started

The high level steps to create a Plugin are:

1. Create a new manifest file for the plugin, and fill in the necessarry information.
1. Create a new project in Visual Studio of type: `Executable (.NET6.0)`.
1. In the new project, reference the nuget package: `Slb.Planck.Extensions.Application.Library`.
1. Create a new file in the project named `Program.cs`.
    - This `program.cs` is the main plugin entry point and uses `PlanckApplication.CreateBuilder()` method to define and configure the plugin.
    - As a starting point you can have a look to the **Demo** plugin.
1. Build the project
1. Create a zip file with the `.plx` extension with all of the data for the plugin. Refer to the `Plugin Package Structure` section of the docs for more info.
1. Upload the `.plx` file in the DrillOps Plugins UI, and test it by enabling the plugin.

For more information on the **DrillOps Plugin** creation process please see [Here](./create-plugin.md).
