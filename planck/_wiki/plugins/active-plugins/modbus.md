# Modbus Plugin

Acquisition Plugin that handle **Modbus TCP/IP** protocol (Read mode only)

## Requirements

The business context is detailed [here](https://dev.azure.com/slb1-swt/Planck/_wiki/wikis/Planck.wiki/15001/DrillOps-Fuel-Monitoring).

The initial requirement in [Azure DevOps](https://dev.azure.com/slb1-swt/Planck/_workitems/edit/1927888).

## Quick Start

The usage of the Plugin is described [Here](https://dev.azure.com/slb1-swt/Planck/_wiki/wikis/Planck.wiki/18020/quick-start).

## Commercial Versions

| RD Version | Plugin Version | generation | xml config file |
| --- | --- | --- | --- |
| master | slb-acquisition-modbus-35.x.x | 2 | none |
| RD 24.04 | slb-acquisition-modbus-34.2.39 | 2 | none |
| RD 23.10 | Slb.Planck.Modbus.Plugin-33.2.3 | 1 | v2 |
| RD 23.04 | Slb.Planck.Modbus.Plugin-32.2.76 | 1 | v1 |
| RD 22.10 | Slb.Planck.Modbus.Plugin-30.2.59 | 1 | v1 |

## Design

### Initial Design

The initial strategy for the implementation of this plugin was:

- Reuse modbus driver used by DART & Helios projects.
- Reuse existing configuration system based on XML file.
- Migrate this modbus driver to NET.6 to allow its integration into Planck repository.
- First version of the plugin must target RD 22.10.

### Update for RD 23.10

Starting with RD 23.10

- The NModus` layer has been replaced by a more recent version available in [dotnet.org](https://www.nuget.org/packages/NModbus/)
- The XML config file has been modified to remove the `path` attribute from `channel` tag.

## Tests

The `Modbus` plugin can be tested through several ways as explained [here](./modbus/tests/integration-tests.md)

## Missing Features

- Plugin should be able to restart all acquisitions automatically after a crash
- Should Plugin warned user if some data does not change anymore

## Known Issue

Message: 'Poll set overwritten'.

- Message observed in SEQ from time to time.
- Seems `_pollsetread` flag check some race condition between a `write` and a `read`.
- Main identified cause: do not "overlap" `modbusAddress` addresses between `register/equipment` sections in the XML config file.
