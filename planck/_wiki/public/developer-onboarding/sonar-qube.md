# SonarQube Configuration

`SonarQube` is an open-source platform developed by `SonarSource` for continuous inspection of code quality to perform automatic reviews with static analysis of code to detect bugs and code smells on 29 programming languages. DrillOps-Rig portfolio under DrillOps contains all the SonarQube projects covering core services, ui and plugins.

![Sonar Qube](./attachments/sonar/sonarqube-project.png)

Any plugin within DrillOps-Rig mono repos needs to be included into a SonarQube scan.

The scan is fully integrated within the build pipeline of the plugin.

A project must be created for your plugin in `SonarQube` system prior to the activation of the code analyze.

## Project creation

The procedure of creating SonarQube projects is handled by `mySLM`. In order to create a new project, you need to send a Form Request (CSV format) to <SLM-Help@slb.com>.

The reference object location must match an existing object defined within the foundation library. If a required reference is not available Infrastructure and Deployment team can assist with adding the require resources.

### Required information

- ProjectName
- ProjectKey
- PortfolioName
- PortfolioKey
- AdminGroupName
- UserGroup
- AdminNames (to be left empty)
- UserNames

### Example

| ProjectName | ProjectKey | Visibility| PortfolioName | PortfolioKey | AdminGroupName | UserGroup | AdminNames | UserNames |
|---|---|---|---|---|---|---|---|---|
`DrillOps.Rig.ext-todo-plugin` | `DrillOps.Rig.ext-todo-plugin` | public | DrillOps-Rig | DrillOps-Rig | DrillOps-Administrators | DrillOps-Users |  | userxxx@slb.com;useryyy@slb.com |

CSV Form Request template can be found [Here](./attachments/sonar/sonarqube-projects-request.csv)

### SonarQube scan activation

Once you received confirmation of the project creation in SonarQube you need to activate the scan in the build pipeline.

To do that edit the global build rules file [build.yaml](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/_config/build.yaml), and set the **allowSonarQubeAnalysis** flag to **true** for your plugin.

    - template: build-component-job.yaml
      parameters:
        job_name: ext_todo_plugin
        component: ext-todo-plugin
        codeSigning: ${{ parameters.codeSigning }}
        pluginStoreBaseUrl: ${{ parameters.pluginStoreBaseUrl }}
        allowSonarQubeAnalysis: 'true'
        npmrcPath: 'web/.npmrc'
        pkgjsonPath: 'web'

Or remove this parameter as it is the default value.

    - template: build-component-job.yaml
      parameters:
        job_name: ext_todo_plugin
        component: ext-todo-plugin
        codeSigning: ${{ parameters.codeSigning }}
        pluginStoreBaseUrl: ${{ parameters.pluginStoreBaseUrl }}
        npmrcPath: 'web/.npmrc'
        pkgjsonPath: 'web'
