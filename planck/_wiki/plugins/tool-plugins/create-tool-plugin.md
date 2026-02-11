# Create Tool Plugin

## Create initial tool plugin

The  `plug-cli` command is available to help create an initial plugin solution. Please refer to the [plugin cli](https://dev.azure.com/slb1-swt/Planck/_wiki/wikis/Developer.wiki/21552/plugin-cli) wiki for details.

The following command was used to create the `TelePacer` tool plugin. Edit the plugin name and the repository location to match your machine.

``` Powershell
plugin-cli new-plugin --name TelePacer --port 12345 --path "D:\repos\planck1\ext-telepacer-plugin" --no-frontend --include-db false --rd master
```

Several items need to be manually updated after running the `plug-cli` command. Compare the output to a current tool plugin and update as necessary as described below..

## Manually create/update tool plugin

* Review _[Commit 50dfb3c5](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master): _Merged PR 425616: feat (xcel-plugin): Initial setup_ for a recent example of creating a new tool plugin
* Create a folder in your local monorepo following the naming convention _ext-toolname-plugin_ replacing "toolname" with your tool's name
* Create a solution following the naming convention _Slb.Planck.Toolname.Plugin_
  * Add a _src_ folder for source code and a _test_ folder for unit tests
* Most items in the sample tool plugin can be used as a guide with minor modification.
* File that can be used as is from sample tool plugin:
  * [launchSettings.json](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master&path=/ext-xcel-plugin/src/Xcel.Plugin/Properties/launchSettings.json)
  * [appsettings.Development.json](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master&path=/ext-xcel-plugin/src/Xcel.Plugin/appsettings.Development.json)
  * [appsettings.json](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master&path=/ext-xcel-plugin/src/Xcel.Plugin/appsettings.json)
* Files that need minor modifications sample tool plugin:
  * [DownholeToolControllers.cs](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master&path=/ext-xcel-plugin/src/Xcel.Plugin/Controllers/DownholeToolController.cs)
  * [manifest.json](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master&path=/ext-xcel-plugin/src/Xcel.Plugin/manifest.json)
  * [Programs.cs](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master&path=/ext-xcel-plugin/src/Xcel.Plugin/Program.cs) (include supported computations)
  * [info.json](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master&path=/ext-xcel-plugin/info.json)
* Add plugin to [_cofig\build.yaml](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master&path=/_config/build.yaml)
* Rename `acquisition-downlink-service\src\Downlink.Service\Catalog\toolname.xml` to [DownlinkCatalog.xml](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master&path=/ext-xcel-plugin/src/Xcel.Plugin/Resources/DownlinkCatalog.xml) and add it to the `Toolname.Plugin` project as a `Resource` property
  * Remove `toolname.xml` from `acquisition-downlink-service`
* Update [acquisition-downlink-service\info.json](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/50dfb3c5504ae4b6d2fac8631ac129df89acac13?refName=refs/heads/master&path=/acquisition-downlink-service/info.json)

## Add recorded mode support

* Rename `acquisition-downhole-computations\src\Acquisition.LogMemory.Service\catalog\TOOLNAME.csv` to [RmCatalog.csv](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/ff463819493358ee9a75dacd3b728fc304de3cbd?refName=refs/heads/master&path=/ext-telescope-plugin/src/TeleScope.Plugin/Resources/RmCatalog.csv) and add it to the `Toolname.Plugin` project as a `Resource` property
  * Remove `TOOLNAME.csv` from `acquisition-downhole-computations`
* Add [DownholeToolRmProcessingControllers.cs](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/ff463819493358ee9a75dacd3b728fc304de3cbd?refName=refs/heads/master&path=/ext-telescope-plugin/src/TeleScope.Plugin/Controllers/DownholeToolRmProcessingController.cs)
* Modify [DownholeToolController.cs](https://dev.azure.com/slb1-swt/Planck/_git/planck/commit/ff463819493358ee9a75dacd3b728fc304de3cbd?refName=refs/heads/master&path=/ext-telescope-plugin/src/TeleScope.Plugin/Controllers/DownholeToolController.cs) to add RmManifest
