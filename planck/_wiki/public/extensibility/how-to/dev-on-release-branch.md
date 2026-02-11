# Plugin Development on a release branch

To ensure your plugin is compatible with a commercial branch all associated developments must be done on top of this branch. 
For instance 22.10, 23.04, 23.10.

Plugins developments on the **master** branch of the **Planck** mono repository should be limited to feasibility or long term developments.  
You always need to keep in mind on which commercial release you want to use your plugin.

![git](./attachments/git-feat-branch.png)

The procedure to apply is the following:

- Setup your dev environment as explained bellow
- Create a feature branch starting from the targeted release.
- Each development can then be done in a **dev** branch.
- Submit Pull Requests to integrate your developments into the feature branch
- Once the plugin is validated you can submit your whole feature branch to the release branch.

Note that:

- during the developments of your plugin for a commercial branch DrillOps platform (core) continues to evolve on the **master** branch of the mono repository.
- You plugin developments must not try to modify or use features from core that are available on **master** only.

## Setup dev environment

### Pickup the RD to use

The first step is to define which RD version is going to be used. This can be done from the Azure DevOps portal. For instance:

- [DrillOps-Pipeline-CI / branch: release/23.04](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=5652&_a=summary&repositoryFilter=474&branchFilter=321211%2C321211%2C321211%2C321211%2C321211)

- [Heisenberg-Pipeline-CI /branch: release/23.04](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=6076&_a=summary&repositoryFilter=477&branchFilter=321246%2C321246%2C321246%2C321246%2C321246)

Select a valid Green build:

Identify a valid RD that has been successfully built. Write down the build number. for instance **23.4.2307121903** in the following screenshot.

![Green RD](./attachments/rd-on-comm-branch.png)

**Attention:** If the build number looks like **23.4.1.2307121904_7078621**, do not take the digits after the **_**.

You can also double check that the package is available by looking into [chocolatey](https://us2204aartd.jfrog.io/ui/repos/tree/General/pip-release-definition-dev).
**drillops** and **heisenberg** sub sections.

### Install the selected RD

Then on your developer machine you can install the RD environment:

- create the environment variable `RT_SAAS_APIKEY` with your JFrog token.
- Execute from a powershell prompt the command: `planck-cli install-rd --feed dev --yes --version '23.4.2307121903'`

You may want to use this powershell script to facilitate the installation of a specific RD on your developer machine.

```powershell
    [CmdletBinding()]
    param (
        [Parameter()]
        [string]
        $rd = '22.10.0.2211181501',
        #'22.10.1.2302151526' heisenberg
        [string]
        [ValidateSet('heisenberg', 'drillops')]
        $prod = 'drillops'
    )
    # RT_SAAS_APIKEY
    # https://us2204aartd.jfrog.io/ui/admin/artifactory/user_profile
    Write-Host "install planck-rd version: $rd, with config: $prod"

    if (!$env:RT_SAAS_APIKEY ) {
        if ($env:us2204aartd) {
            $envKey = $env:us2204aartd -split ':'
            $env:RT_SAAS_APIKEY = $envKey[1]
            [Environment]::SetEnvironmentVariable('RT_SAAS_APIKEY', $env:RT_SAAS_APIKEY, 'User')
        } else {
            write-Host "need to set environment variable: RT_SAAS_APIKEY, please copy the API key from Jfrog"
            $env:RT_SAAS_APIKEY = Read-Host "API Key:"
            [Environment]::SetEnvironmentVariable('RT_SAAS_APIKEY', $env:RT_SAAS_APIKEY, 'User')
        }
    }

    # need to install it to install the web related packages
    # to enable 'URL Rewrite' in iis website
    # https://www.microsoft.com/en-us/download/details.aspx?id=47333
    choco install iis-arr-embedded -y
    # planck-cli install-rd --help
    planck-cli install-rd --feed dev --yes --version $rd --product $prod  # --dry-run  # last 22.10 in dev feed
```

## planck-cli

Once you have installed the RD check that you are using the right `planck-cli` tool as explain [here](../../developer-onboarding/tools/planck-cli.md).

## Build the plugin

When developing on a commercial branch you may have to launch manually the build of your plugin using the [Planck](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=5782)  build pipeline. See [Here](./../../developer-onboarding/plugin-store.md) for the procedure.

## Notes

You are responsible for the test and validation of your plugin on the targeted deployment.

When you push on the release branch (red arrow on the diagram above), the **QA Manager** and the **Rig Architect** are notified. They are the only ones that can validate the publication of your plugin in a commercial branch.

The same procedure should be applied for fixes on an commercial plugin.
