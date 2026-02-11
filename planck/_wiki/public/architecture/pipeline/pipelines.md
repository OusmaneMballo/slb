# Pipelines

We have numerous automated, CI/CD workflows built on top of the planck / RD repositories that enhance the general developer experience.

## Builds

[Builds](https://slb1-swt.visualstudio.com/Planck/_build?definitionId=5782)

Builds the source code, runs the unit tests, and produces the final artifacts

- Nuget package - C# projects that end with `*.Library` or `*.Messages` will automatically be packaged as a nuget package. Any C# projects included in `"nugetPackages": [ MyProject.csproj ]` within the `info.json` file will also have a nuget package created.
- Chocolatey package - C# projects that end in `*.Service` will be automatically packaged as a chocolatey package.
- PLX package - C# plugin projects that end in `*.Plugin` will be packaged as a `.plx` (Planck Extension) file.
- Some components within the monorepo have their own nested build file that are referenced from this file.

## Release Definition Upgrade

[Release Definition Upgrade](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=17397)

Once every hour, each release-definition (heisenberg, drillops, ...) is updated with latest (compatible) versions of the included packages. If new versions are found, the appropriate Release Definition files (**RD**) are updated and pushed.  

- Integration Test Pipelines
- CI Pipelines - Whenever Release Definition files are updated by the auto upgrade mechanism described above, an integration test pipline is launched and the integration tests are executed.
  - [DrillOps CI](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=5652)
  - [Heisenberg CI](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=6076)

## Manual Pipelines

Developers are encouraged to run manual pipelines before merging major changes. To do this, they would create a branch in the RD repository ([release-definition-drillops](https://dev.azure.com/slb1-swt/Planck/_git/release-definition-drillops) or [release-definition-heisenberg](https://dev.azure.com/slb1-swt/Planck/_git/release-definition-heisenberg)) and make their changes to the RD. Then they would manually trigger one of the manual pipelines below.

- [DrillOps Manual](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=5795)
- [Heisenberg Manual](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=6050)

## Slack Notifications

Each of the Azure Devops pipelines trigger a webhook that formats and publishes the build results to various Slack channels, mentioning the involved contributors.

- integration test pipelines (master & release) -> `#pipelines`
- normal builds -> `#hooks`
- certificate checks -> `#pipelines`

The code for the azure functions can be found at `_misc/az-fns` and there is a bicep file (`_misc/az-fns/main.bicep`) that can be used to re-provision the environment.
the build file `_misc/az-fns/build-component-job.yaml` will re-provision (currently commented out) and deploy the functions.

## Wiki

Our [wiki](https://slb1-swt.visualstudio.com/Planck/_git/planck?path=/_wiki) has a dedicated [build](https://slb1-swt.visualstudio.com/Planck/_git/planck?path=/_wiki/.build/build-component.yaml) that will scan for relative links that are dead and attachments that are not in the proper sub-folders.
