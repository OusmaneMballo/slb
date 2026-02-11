# Add plugin dependencies 

The Identity service is capable to install NuGet or Chocolatey packages during plugin installation. To incorporate dependencies into your plugin, adhere to the following steps:


1. Add `dependencies` section to the manifest plugin as shown below:

```json
{
  "dependencies": {
		"Package.Name": {
			"version": "1.2.3",
			"services": ["Slb.Planck.Service.Name"]
		}
  }
}
```
where: 
- `Package.Name` - unique package name
- `version` - package version
- `services` (optional) - list of services installed by the package. That list is used for monitoring purposes.

2. Include the desired NuGet package within the PLX file. This file can be stored in any directory, such as 'dependencies'. However, the file name format should be `{PackageName}.{PackageVersion}.nupkg`. For example: `Package.Name.1.2.3.nupkg`. Please note that only local dependencies, those included in the plugin (PLX), are currently supported.

## Dependencies (un)installation notes

- If any version of the package is already installed, the package installation process will be skipped.
- In the event of a failed package installation, the Identity service will proceed to the installation of another dependency or the plugin itself.
- When a plugin is disabled, its service dependencies will also be disabled, unless they are required by another plugin. The same principle applies to enabling a plugin.
- Dependencies will not be uninstalled if another plugin is using the same packages.
