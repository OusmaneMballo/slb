# Plugin Manifest

The plugin manifest file (`manifest.json`) describes your plugin, its capabilities and its dependencies.

The information specified here are analyzed by the DrillOps framework when a plugin is installed or at startup.

Find bellow the manifest description with its main attributes :

```json
{
    "schemaVersion": "",
    "id": "",
    "name": "",
    "version": "",
    "date": "",
    "description": "",
    "publisher": "",
    "icon": "",
    "tags": [],
    "implements": [],
    "deploymentTargets": [],
    "features": {
      "feature_id": {
            "name": "Feature name",
            "description": "Feature description",
            "targetApplication": "setup|execution"
        }
    },
    "entryPoint": "",
    "ui": {
        "home": "",
        "modules": [
            {
                "name": "",
                "target": "",
                "entry": "",
                "parts": {
                    "features": [
                        {
                            "path": "",
                            "name": "",
                            "icon": "",
                            "featureId": "",
                            "displayOrder": 20
                        }
                    ],
                    "widgets": [
                        {
                            "componentName": "",
                            "minWidth": 12,
                            "minHeight": 6,
                            "title": "",
                            "description": "",
                            "icon": "",
                            "featureId": ""
                        }
                    ]
                }
            }
        ]
    }
}
```

## Manifest Contents

* **_schemaVersion_:** Represents the version of the manifest schema which is the structure of the json document.
* **_name_:** Is the name of your plugin and the display name shown on the UI.
* **_id_:** Globally unique identifier of the plugin that should follow the pattern: `company-scope-name` where scope is optional. Example: `slb-acquisition-modbus`.
* **_version_:** It is the version number of your plugin, it will be shown in web interface.
* **_date_:** Represent the publication date of your plugin, it will be shown in web interface.
* **_description_:** The description of your plugin, it will be shown in web interface.
* **_publisher_:** The name of the plugin publisher. By default this value is `SLB`.
* **_icon_:** Base-64 encoded string of the icon to display on the UI. Example `"icon": "data:image/png;base64,iVBORw0KGgoAAAANSUhEUg..."`
* **_tags_:** List of words to give any idea about your plugin services.
* **_implements_:** List of interfaces implemented by the plugin. Each interface usually aligns with a single controller. The ID specified here must match the ID defined in the OpenAPI specification for the API. Example  `"implements": [ "AutoDownlinkV1" ]`
* **_features_:** List (Dictionary) of features provided by the plugin (optional). We strongly recommend that you read this [page](./../../Architecture/drillops/feature-management.md) about the `feature management` and about the `users and roles`
* **_deploymentTargets_:** Minimum version of DrillOps the plugin will work on. Possible values: `[drillops:<version>, heisenberg:<version>]`. The version should be an exact version number (wildcards are not supported). Example: `drillops:22.10.0` means this plugin will work on DrillOps version 22.10.0 and above. If a new version of DrillOps is released that is incompatible with your plugin, please release a new version of your plugin that is compatible, and set the deploymentTarget to the new drillops version.
* **_entryPoint_:** Represent the entry point of the code where the main function resides. Example `"entryPoint": "Slb.Planck.Your_Plugin_Name.Plugin.exe"`.
* **_ui_:** Represent your plugin web interface components:
    * **_home_:**  Content your web interface binaries path.
    * **_modules_:** List of your web interface modules. Each module content the following attributes:
    
    ```json
    {
        "name": "Your_Plugin_Id", //Example: slb-acquisition-modbus
        "target": "setup/Your_Plugin_Name",
        "entry": "remoteEntry.mjs",
        "type": "feature",
        "parts": {
            "todo": {
                "path": "tasks",
                "name": "Tasks",
                "icon": "checklist",
                "featureId": "page:todo",
                "displayOrder": 1
            }
        }
    }
    ```
