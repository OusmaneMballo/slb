# DrillOps Modbus acquisition Plugin

# Overview

Documentation for this plugin is hosted [here](../_wiki/plugins/active-plugins/modbus.md)

# WARNING

This version on master is under construction to investigate migration to new openapis 

# How to build 

## front-end.

```shell
cd web
npx yarn install
npm run build:web-plugin:prod 
```

## backend & plugin

```shell
dotnet build Slb.Planck.Modbus.Plugin.sln /p:Configuration=Release /p:Platform="Any CPU"
```

Plugin package is:`Slb.Planck.Modbus.Plugin.plx`

# Runtime Configuration

An optional configuration file can be specified.
The file must be `C:\PlanckData\Services\Slb.Planck.Modbus.Plugin\config.json`

The supported options are

```
{
  "ShowAcquisitionInLog": true	// [default= false]
  "RespondTimeout": 4242		// [default= 3000 (milliseconds)]		 
}
```
