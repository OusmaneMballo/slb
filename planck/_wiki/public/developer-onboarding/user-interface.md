# Plugin user interface

The DrillOps user interface is composed of many components:

- App Shell: Standalone web application hosting application and plugins
- Application: Collection of plugins (example: Setup, Execution...)
- Plugin: Collection of features in an application
- Feature: Represents a sub-domain (example: Well Program, Well Monitoring...)
- Feature view: Single or multiple views representing the feature workflow
- Dynamic view: Smallest self-contained UI pieces that can be shared between plugins e.g. TC Plot, Radial plot

![DrillOps ui](./attachments/drillops-ui.png)

The views can be built using web components from the [DrillOps component library](https://victorious-field-029f42510.2.azurestaticapps.net/)
