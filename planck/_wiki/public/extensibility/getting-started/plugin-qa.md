# Plugin Quality Assurance

In order to monitor the code quality of your plugin developments, you can activate the tools listed bellow.

## SonarQube

All code in the **Planck** mono repos should be monitored by [**SonarQube**](https://sonarqube.slb.com/projects) third party tool.  
The activation of this monitoring must be done for each plugin by following this [procedure](../../developer-onboarding/sonar-qube.md).

## WhiteSource

In addition to code quality monitoring the **Planck** mono repos is monitored for known vulnerability through the [**WhiteSource**](https://app-eu.whitesourcesoftware.com/Wss/WSS.html#!home) third party tool.  this tool scans for [security vulnerabilities](https://www.cvedetails.com/) and [forbidden open source licenses](https://wiki.slb.com/display/sdlcwiki/Open+Source+License+Matrix).

## Unit tests

Unit tests in both BackEnd and FrontEnd are highly recommended.

The recommended frameworks are:

- BackEnd: XUnit
- FrontEnd: jest

You also need to specify the `runWebQA: true` parameter into the [build.yaml](https://slb1-swt.visualstudio.com/_git/planck?path=/_config/build.yaml) file for your plugin.

## Linting

The FrontEnd part of the plugin should have the **linting** step activated in order to harmonize typescript code.
To activate it specify `runWebLint:true` parameter into the [build.yaml](https://slb1-swt.visualstudio.com/_git/planck?path=/_config/build.yaml) file.

Ensure that the `lint` rule in the plugin `package.json` file is correctly specified: `"lint": "nx lint feature-pages"`

## Integration Tests

... section To be continued ....

Integration tests can also be implemented at a plugin level.
An example can be found [Here](https://slb1-swt.visualstudio.com/_git/planck?path=/planck-integration-test/src/Downlink.IntegrationTests/AutoDownlinkTests.cs).
