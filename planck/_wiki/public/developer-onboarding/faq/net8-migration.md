# .NET8 migration

Support for **.NET6** will end on November 12th 2024.

Most of core services have already been migrated to **.NET8**.

Next RD (24.10) will support both **.NET6** and **.NET8**.

if you want to migrate your plugin:

1. Ensure you have [net 8 runtime](https://dotnet.microsoft.com/en-us/download/dotnet/8.0).

1. Use the [ugrade assistant tool](https://learn.microsoft.com/en-us/dotnet/core/porting/upgrade-assistant-overview?WT.mc_id=dotnet-35129-website#upgrade-with-the-cli-tool).

1. With the command: `upgrade-assistant.exe upgrade --skip-backup --targetFramework net8.0 SOLUTION_OR_PROJECT_NAME`
