# DevOps for Plugins

This tutorial explains how to:

- Build your plugin into the global Planck mono repository.
- Generate your plugin extension file (.plx) file and publish it in the [Extensions](https://us2204aartd.jfrog.io/ui/repos/tree/General/extensions) repository folder.

**Note**: For this tutorial we will use the Helloworld-Plugin

## Build your plugin in the Planck CI/CD

To have your plugin built by the global pipeline, you need to add it into the build definition file: `build.yaml`.

This file is located into `\\planck\_config` folder.

To include a plugin based on C# and Angular, you need to use the `build-component-job.yaml` template by adding the following yaml section:

```YAML
- template: build-component-job.yaml
  parameters:
    job_name: ext_helloworld_plugin
    component: ext-helloworld-plugin
    codeSigning: ${{ parameters.codeSigning }}
    pluginStoreBaseUrl: ${{ parameters.pluginStoreBaseUrl }}
    allowSonarQubeAnalysis: 'true'
    npmrcPath: 'web/.npmrc'
    pkgjsonPath: 'web'
```

If your plugin uses Python, you need to use the `build-python-plugin.yaml` template by adding the following yaml section:

```YAML
- template: build-python-plugin.yaml
  parameters:
    job_name: ext_helloworld_plugin
    component: ext-helloworld-plugin
    pluginStoreBaseUrl: ${{ parameters.pluginStoreBaseUrl }}
    codeSigning: ${{ parameters.codeSigning }}
    allowSonarQubeAnalysis: 'true'
    npmrcPath: 'web/.npmrc'
    pkgjsonPath: 'web'
    build_app: true
    app_name: ext-py-helloworld-plugin
    app_package_name: ext-py-helloworld-plugin
    app_entry: ext-py-helloworld-plugin.spec
    app_path: webapp
    app_single_exe: false
    python_version: 3.7
    pylint_min_score: 2
```

**Note-1**: If your plugin requires specific build steps please contact the extensibility team.

**Note-2**: Ensure you have created the SonarQube project before activating the parameter allowSonarQubeAnalysis.

**Note-3**: The parameter pluginStoreBaseUrl is set by default as the repository extensions folder in Artifactory.

Once your plugin is added into `build.yaml`, the build of your plugin is handled by the Planck CI/CD.
This also means you become accountable for the green policy of the different build pipelines running on the mono repos.

![DevOps build](./attachments/devops-build.png)

The build of your plugin is triggered either by submitting a `Pull Request` or when your Pull Request is merged into `master`.

## Generate your plugin extension file (.plx)

During the build the plugin extension file (.plx) will be generated and published both as a build artifact and into the chocolatey repository ([Extensions](https://us2204aartd.jfrog.io/ui/repos/tree/General/extensions)).

![DevOps artifact](./attachments/devops-plugin-artifact.png)

![JFrog plugins](./attachments/jfrog-plugins.png)

The version of the plugin extension file is built from the `version` attribute in the plugin `info.json` file.

```JSON
{
    "serviceName": "Slb.Planck.Helloworld.Plugin",
    "ProjectType": "aspnetcoreapp",
    "choco": "standard",
    "unitTestDlls": "*",
    "MSBuildVersion": "17",
    "version": "{{release}}.2.5"
}
```

**Note-1**: You are responsible for increasing the version number of the plugin to ensure you have a new publication in Chocolatey.

**Note-2**: for Pull Request builds, the **.plx** file is published under the `misc` sub-folder in Chocolatey. A random number is automatically generated for you (i.e. Slb.Planck.Helloworld.Plugin-32.2.5-vmerge6468603.plx).

It is a good practice to install and test the plugin file from your Pull Request in you dev environment before completing the Pull Request.
