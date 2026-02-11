# Plugin store

## Where is the plugin store located in DrillOps ?

The plugin store can be reached in the "Setup" application of DrillOps, by clicking on the `Plugins` entry in the feature navigation bar

![Plugins](./attachments/menu-plugins.png)

## What is it used for ?

The store page can be used to:

- see which plugins are already installed
- browse/search for available plugins
- download/install more plugins
- enable/disable a plugin
- uninstall a plugin

![Plugins store](./attachments/plugin-store.png)

## Sources

The system detect your environment machine (dev or prod env), check if you have access to the sources (dev and/or prod) and load all the plugins witch corresponding to your environment.
**Note:** If Your dev Environment is not able to load the dev sources, you should check if the `dev-mode` is enabled by checking the `PLANCK_PRODUCT_VERSION` system variable is set to `0.0.0-dev`.

![PLANCK_PRODUCT_VERSION](./attachments/planck_product_var_env.png)

If dev-mode is not enabled, you can enabled by running the planck-cli command:
```cmd
planck-cli dev-mode --on
```
That command activates dev sources.

## Filters / Search

- The store can be searched. Key words will be searched in the plugin names, tags can be searched by using "@".
- Only plugins declared compatible with the current RD are displayed on the store page.
- A plugin locally stored on the user's computer can also be manually loaded into DrillOps by using the "Add Plugin" button, and then, by dragging the plx file on the screen when prompted for it.

![Add plugin button](./attachments/btn-add-plugin.png)

## Pipelines

All plugins pushed to the DevOps code repository are automatically packaged and pushed to the "development source".
As of today, the process to push plugins to the production source is manual.

## Back-end

The back end of the store is using Artifactory from JFrog. The default source (production) and its associated access token are defined in `IdentityConfiguration.json`. Developer users have the possibility to create their own plugin repository and link it to their DrillOps store.

## Common questions/errors

I cannot find the plugin I'm looking for in the store...

- Is your store linked to the right source ?
- Is a version of your plugin compatible with your current DrillOps RD available in the source ? (check the `deploymentTargets` section of your manifest)
- Was your development plugin successfully pushed to the store (did its associated pipeline end with no error ?)
- Was your production plugin successfully pushed to the store (this operation has to be done manually by an administrator)
- Can the repository (Artifactory) be reached, is there any firewall rule blocking its access ?
