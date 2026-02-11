# Template for Plugin Backend

Visual Studio template to generate a Plugin Backend

This template has been generated following these [recommendations](https://learn.microsoft.com/en-us/dotnet/core/tools/custom-templates).

## how to build locally

Open a powershell prompt in folder `_misc/template-plugin`.

Type command `./build.ps1`

Nuget Package `Slb.Planck.Template.Plugin.tests.0.0.1.nupkg` is generated in `deploy` sub folder.

### testing the built package

To test your locally built nuget package, you can install it using the command: `dotnet new install deploy/Slb.Planck.Template.Plugin.tests.0.0.1.nupkg`.

It should be then available in Visual Studio under the name: `Planck Plugin (SLB)`

to uninstall you debug version use the command: `dotnet new uninstall Slb.Planck.Template.Plugin`

## CI/CD Build

When built by the pipeline the template nuget packages are generated in [JFrog repository](https://us2204aartd.jfrog.io/ui/repos/tree/General/nuget-dev-local/Slb.Planck.Template.Plugin).
