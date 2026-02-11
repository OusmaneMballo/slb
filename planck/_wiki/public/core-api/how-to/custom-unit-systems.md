# Custom unit systems

From the System Settings page you can Import or Export unit systems.

It is also possible to create a specific unit system to customise the display of the DrillOps platform.

## Import custom unit systems

- Creates a **.csv** file (e.g., using Excel) defining one or more custom unit systems.
    * The first section declares the custom systems and the built-in systems they are based on.
    * The second section defines unit assignments for the custom systems. These override corresponding assignments in the base systems.
    * [example file](../attachments/how-to/custom-unit-systems/custom-unit-systems-example-file.csv)
- Selects *Import Custom Unit Systems* specifying the file to import.
- System validates the file and adds or replaces the custom systems it defines
    * If there are any errors, they are displayed and no custom systems are created or replaced
    * If there are no errors and the import will replace any existing custom systems, warn that changes during operation is not supported and requires a system restart.

## Export custom unit systems

- Selects *Export Custom Unit Systems* specifying the systems to export
- System downloads the selected systems as a .csv file (same format as import) via browser download

## Workflow

When a custom unit system has been imported into DrillOps, it is handled using the following workflow:

![unit system worflow](../attachments/how-to/custom-unit-systems/custom-unit-systems-overview.png)
