# Taurus Plugin

Visualization plugin for `Surface Testing` department.

Initial version of the plugin has been created for `RD 23.10`.

Project located in [ext-taurus-plugin](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/ext-taurus-plugin) folder.

## Taurus developers

For details on how to onboard Taurus developers have a look [Here](./taurus/developers.md).

## Tests

Taurus team is using a HPE machine for their tests. The HPE is physically connected into the `GeoNext` Lab (Bat3/Fl0).

The deployment of the HPE is handled through the [Doremi](https://www.doremi.slb.com) platform.
The device is registered as:

- Project: `SENG - Concerto Lab`.
- Device:  `Cn62290fav`.

Once deployed, DrillOps-Rig for Taurus is accessible at: [https://163.187.165.212:5114/home](https://163.187.165.212:5114/home).

### Logbooks

Details of the operations on the HPE are centralized [Here](./taurus/history.md).

### Troubleshooting

The `jump-host` of the HPE is accessible at `https://163.187.165.212:5120`.

- The user is: `drillops`
- The password can be retrieved from Doremi platform (need specific rights).

If prompted for PIN code ask team member or Doremi admins.

Once in the `jump-host`:

- From there you can access the `apps-pi` vm by RDC on `192.168.80.10`.
- SEQ: `https://drillops.rig/log`
- Swagger: `https://drillops.rig/api/swagger/ui/index`

SEQ logs on the HPE may be located at: `163.187.165.212:5341`.
