# Introduction

## DrillOps Extensibility

- Provides an easy and flexible way to extend the DrillOps platform
- Allows internal and external parties to quickly implement and deploy new features
- Leverages an existing and rich software solution with a large footprint in the field
- Has a centralized support provided by DrillOps Extensibility team in SRPC

![plugin scope](./attachments/pluginscope.png)

## A flexible edge plugin architecture

- Access to all DrillOps edge services, to all data channels
- Plugins are self contained bundles (front + back end)
- Native Language is C#, with capability to interface with other languages like Python

![languages](./attachments/languages.png)

## No dependency on DrillOps Engineering team or DrillOps release cycles

Each plugin team manages plugin requirements, development, tests, validation, and releases at its own pace. A new plugin (or an updated version of a plugin) can be deployed on a rig without the need to wait for the next DrillOps rig release, as long as it's compatible with the framework currently in use on this rig. 

## Full DrillOps edge UX integration

Plugins are fully integrated into DrillOps screens, Plugins use web components designed for DrillOps. As a consequence the plugin UX is guaranteed consistent with the DrillOps environment.

![drillops ui](./attachments/drillops-ui.png)

## Availability of an edge "plugin store"

A plugin store is available from inside the DrillOps rig user interface. It allows easy browsing and deployment of plugins at the rig. Its backend is a plugin repository, in which plugins are pushed automatically by DevOps pipelines.

![plugin store](./attachments/plugin-store.png)

More information about the plugin store can be found [here](../developer-onboarding/plugin-store.md).

## How to develop rig plugins

![new plugin process](./attachments/new-plugin-process.png)

New 2nd party DrillOps plugin ideas have to be submitted to the Extensibility team. Depending on scope, elements of information will have to be provided and various reviews will be organized (with architects etc...).

Once plugin concepts have been validated, they are defined as dependency of DrillOps rig as per SBG governance.

Plugin developers need to install a DrillOps development environment on their local computers. Knowledge of C# (for back end) and Angular (for front-end) are the minimum requirements needed for an edge plugin developer. In the case of python-centric plugins, the C# knowledge needed can be minimal. Plugin teams are responsible for development and testing of the plugin.

For a plugin to be approved and be part of the "production store" it needs to follow an acceptance stage driven by the DrillOps team.

For details about the governance process, please read [here](./governance.md).

## DevOps for rig plugins, CI/CD integration

DrillOps edge plugins are packaged as "plx" files, containing front end and back end component, some resource files, and a manifest file describing the plugin, its properties and compatibility information. These packages are automatically created by DevOps pipelines, and optionally published to the plugin store.

For more information please visit this [section](../developer-onboarding/devops.md).
