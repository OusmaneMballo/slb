# Add a Plugin Source

When a plugin is built by the CI/CD, it is automatically published into the [Development Artifactory extension folder](https://us2204aartd.jfrog.io/artifactory/extensions/).

To facilitate developments, this folder can be defined as a plugin source in the DrillOps Plugin page.
To do so, go to the Setup application (from the main DrillOps page) (localhost), then select Plugins page, click on settings and Add New Source button

![plugin-source](./attachments/plugin-source.PNG)

On the pop up screen, enter:

- Name: Anything you want, this is an alias (Example dev-store)
- URL: https://us2204aartd.jfrog.io/artifactory/extensions
- ApiKey: your ldap and your API Key from artifactory separated by a colon. Example: jdoe:AKCp5ekcNe...

To get your API Key you need to go to your [Profile page into Artifactory](https://us2204aartd.jfrog.io/ui/user_profile),
Click on "Edit profile" option once you click on your name at the top right.

![plugin-source](./attachments/jfrog-key.PNG)

Note: If you don't have access to Artifactory, please contact your project manager.
