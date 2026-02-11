# Feature management

Feature management is the processes by which we hide/show various UI elements (e.g., pages, buttons) based on user permissions. This means that the Driller and the MWD engineer are able to see different pages/views based on the permissions of their user account.

Screenshot of the current feature management UI:

![UI](./attachments/feature-management/features-ui.png)

## Concepts

### Users

* After a fresh deployment, there will only be a single user in the system (Admin user)
  * Default `administrator` role and default `admin` (password: `slb1234`) user should be created.
* The Admin user can create as many users as needed for the job
* Users can be associated to one or many roles

### Roles

* The system will not have any pre-defined roles after a new deployment
* First step after deployment is for the Admin to create roles and users.
* Admin can create as many roles as needed for the job and can name them as appropriate.
* Part of the role creation workflow is to associate features to roles

### Features

* Features are anything that the user can interact with on the UI.
* Features are usually pages or workflows.
* Example (below):
  * Both the DD and the Driller can view the Downlink page
  * DD can request downlinks, but only the Driller can accept/start a downlink.
  
![Concepts](./attachments/feature-management/features-concepts.png)

## Breaking changes

* [Authorization table](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/core-identity-service/src/UserManagement.AuthorizationTable/XML/AuthorizationTable.xml&version=GBrelease/23.04&_a=contents) is deprecated. Features are defined either in core manifest or in plugin manifest. Core manifest (`CoreManifest.json`) is part of
[heisenberg-config](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/heisenberg-config) and [drillops-config](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/drillops-config) projects.
* Feature id must be properly namespaced to avoid conflicts with other services/plugins.
* Features are linked to the user roles, do not use them for service availability/deployment checks (e.g. Rig vs Town).
* New features should be added to plugin manifest or CoreManifest. Here is the last snapshot of identity configuration ([IdentityConfiguration.json](./attachments/feature-management/IdentityConfiguration.json)) according to "Authorization table".

## How to migrate a plugin

1. Identify list of features that are used in the plugin

1. Include that list in plugin's manifest. Add a proper and user friendly name and description as shown in sample below.

    ```json
    {
        "name": "Slb.Planck.Core.SamplePlugin",
        "id": "sample-plugin",
        "version": "33.0.0",
        "features":{
            "page:sampleplugin:surveys": {
                "name": "Sample plugin page",
                "description": "Provides access to sample plugin page",
                "targetApplication": "da8f3c48-a690-4bac-9b07-bb39cb4bbfc9"
            }
        }
    }
    ```

    `features` is dictionary object where:

    * key is a feature id
    * value is a feature object
    * `name` - Feature name
    * `description` - Feature description
    * `targetApplication` - target application id (guid of setup/execution/user-management/health-monitoring/...)

1. To make feature's id unique across the system, identity service returns features ids with plugin id added as a prefix e.g. `sample-plugin|page:sampleplugin:surveys`, front-end should expect and check for global ids.

1. Remove any role hardcode from code, use features instead - roles are dynamic and features are defined by the app.

## How to migrate a service

Similar proccess as for a plugin with the only difference - `CoreManifest.json` file should be updated instead of plugin manifest file. `CoreManifest.json` is part of [heisenberg-config](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/heisenberg-config) and [drillops-config](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/drillops-config) projects and also can be found in `%PLANK_CONFIG_DIR%` folder.
For example, for `telemetry` service, extract all features from `core` section into `telemetry`.

```json
[
    {
        "id": "core",
        "name":"Core",
        "features": {},
    },
    {
        "id": "telemetry",
        "name":"Telemetry",
        "features": {
            "page:mwd:telemetry": {
                "description": "Default view",
                "name": "Telemetry (page:mwd:telemetry)",
                "targetApplication": "execution"
            },
            "page:mwd:telemetry:advanced-mode-feature": {
                "description": "Troubleshooting view",
                "name": "Telemetry (page:mwd:telemetry:advanced-mode-feature)",
                "targetApplication": "execution"
            },
            "page:mwd:telemetry:mismatched-em-tool-id-stream": {
                "description": "mwd-pages",
                "name": "Telemetry (page:mwd:telemetry:mismatched-em-tool-id-stream)",
                "targetApplication": "execution"
            },
            "page:mwd:telemetry:pbin-export": {
                "description": "PBIN export",
                "name": "Telemetry (page:mwd:telemetry:pbin-export)",
                "targetApplication": "execution"
            }
        }
    }
]
```

## List of affected services/teams

The entire list of features can be found [here](https://slb001-my.sharepoint.com/:x:/g/personal/aekimov2_slb_com/Efi8oDPMc9pLnArHr_XHuUUB8KtV_FBfr00os305IjH2Yg?e=1E1Ily).

## Dev Environment

The easiest way to set up dev environment is to run `planck-cli upgrade` command. It upgrades all packages to the latest version and creates `testuser1` user with all available features assigned.

You can also create/recreate user using `planck-cli create-user` command.

Steps:

1. Update [heisenberg-config](https://us2204aartd.jfrog.io/ui/packages/nuget:%2F%2Fheisenberg-config) or [drillops-config](https://us2204aartd.jfrog.io/ui/packages/nuget:%2F%2Fdrillops-config) and [Slb.Planck.Core.Identity.Service](https://us2204aartd.jfrog.io/ui/packages/nuget:%2F%2FSlb.Planck.Core.Identity.Service) service.
2. Run the system `planck-cli start`, make sure that identity service is up and running.
3. Run `planck-cli create-user --all --force`. Note: This command is available in planck-cli in v33.4.9 and above.

```text
 planck-cli create-user --help

--- planck-cli: version 33.4.9 ---

  --credentials    Username:Password to connect to identity service (e.g. admin:slb1234)
  --endpoint       Identity service endpoint, Default is http://localhost:9320/
  --username       user to create
  --password       user password
  --role           role name
  --force          whether to proceed if user or role already exists
  --all            whether to include system features (user management)
  --help           Display this help screen.
```

Note: Use that command for development/testing purpose only.

Alternative approach is to use import/export functionality.

Steps:

1. Make sure authentication is install on target environment if not run `planck-cli proxy --type="heisenberg"`.
2. Login as `admin` (password: `slb1234`). Same user is used for both Drillops and ConnectBHA setups.
3. Import identity configuration (e.g. [the latest snapshot](./attachments/feature-management/IdentityConfiguration.json) based on Authorization table).
