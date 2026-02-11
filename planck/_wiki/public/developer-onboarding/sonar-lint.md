# SonarQube Local Check

## Performing Code analysis locally before committing code

1. Download and install SonarLint plugin for VisualStudio from <https://github.com/SonarSource/sonarlint-visualstudio>

1. Connect to Planck code analysis server by selecting the `Analyze/Manage SonarQube Connections...` menu item.

    * In [SonarQube server](https://sonarqube.slb.com/account/security) generate a new token and copy it.

    * Opens a connection window. Use <https://sonarqube.slb.com/> as server name and past your token in the `Username/Token` field.

    ![ ](./attachments/sonar/sonarlint-1.png)

1. You should see the list of projects on your SonarQube server.

    Right click and choose "Bind" to connect the solution to the SonarQube project.

    ![ ](./attachments/sonar/sonarlint-2.png)

1. This pulls down the settings from the SonarQube server.

1. You will see the configured issues showing up inside Visual Studio.

1. Review and address these issues before committing the code
