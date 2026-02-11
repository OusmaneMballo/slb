# initial migration from testing repository

This section is kept for archive. Started with RD 23.10 the NModbus part has been replaced by [dotnet.org](https://www.nuget.org/packages/NModbus/).

## upgrade modbus driver to dotnet6

The branch is created from the Dart repo's mater branch: 
https://dev.azure.com/slb1-swt/TestingAcquisition/_git/Dart?path=%2Fwtap_common%2FModbus&version=GBjsong12%2Ffeat%2Fmodbus-diver-dotnet6&_a=contents

current it updated to dotnet 6 and dotnet standard from dotnet framework 4.1

## Upgrading process can refer

https://dotnet.microsoft.com/en-us/platform/upgrade-assistant/tutorial/install-upgrade-assistant
upgrade-assistant upgrade -t LTS .\Modbus.sln

## nuget package generation

during build the nuget pakcage can be generated directly.
https://learn.microsoft.com/en-us/nuget/reference/msbuild-targets

the packages are uploaded to jfrog, the address:
https://us2204aartd.jfrog.io/ui/repos/tree/General/nuget-dev-local/Dart

currently there are three packages: Dart.IModbusPackage.2.4.2.2.symbols.nupkg, Dart.NModbus.2.1.0.symbols.nupkg, and Dart.ModbusDriver.2.4.2.2.symbols.nupkg

we just need to add the Dart.ModbusDriver.2.4.2.2.symbols.nupkg to our project, and the other 2 are just dependencies of this package.

the nuget package include pdb files to support debug, and src is also included for reference.
