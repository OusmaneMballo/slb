# Setup Development Environment

## Developer Environment

Software development for Planck is primarily divided into two areas, **Core Services** and **Web Client**. The following sections detail the required software, installation and configuration steps needed for developers to work on the platform.

### GIT 2.8+

Follow [Setup git](./setup-git.md)

### .NET Framework

The core services Planck development environment is a basic .NET development environment. Make sure that [.Net 6 runtime](https://dotnet.microsoft.com/en-us/download/dotnet/6.0) is installed on your machine.  

### Visual Studio

1. Run installer for Visual Studio
1. Select the following options (or others as needed):

        [ ] Universal Windows Platform development
        [X] .NET desktop development
        [X] Desktop development with C++
        [X] ASP.NET and web development
        [X] Python development
        [ ] Data storage and processing
        [ ] Office/SharePoint development
        [X] Azure development
        [X] Node.js development
        [ ] Data science and analytical applications
        [ ] Mobile development with .NET
        [ ] Mobile development with JavaScript
        [ ] Game development with C++
        [ ] Game development with Unity
        [ ] Mobile development with C++
        [ ] Visual Studio extension development
        [X] .NET Core cross-platform development
        [ ] Linux development with C++

1. Reboot to complete installation
1. Install the [Visual C++ Redistributable for Visual Studio 2012](https://www.microsoft.com/en-us/download/details.aspx?id=30679) - required for ComputationProcesses.

### Chocolatey

Install from <https://chocolatey.org/install>

Run `choco -v` to verify the version.

### Add NuGet & Choco sources

1. Login to artifactory at <https://us2204aartd.jfrog.io/artifactory/webapp> (Use SAML SSO button - No credentials)
1. Go to [your profile](https://us2204aartd.jfrog.io/ui/admin/artifactory/user_profile) by clicking on your alias on the top right corner and selecting "Edit Profile".
1. Under `Authentication Settings -> API Key` use the existing apikey or generate a new one. The alias is your SLB user name without the `@slb.com` and all lower case.
1. Add Nugets sources:

	```
	   nuget sources add -Name "nuget.org.v2"  -Source "https://www.nuget.org/api/v2"
	   nuget sources add -Name "nuget-dev-local"   -Source "https://us2204aartd.jfrog.io/artifactory/api/nuget/nuget-dev-local" -UserName <alias> -Password <apikey>
	```
1. Add Choco sources:
    
	```
	choco source add -n=choco-dev-local            -s=https://us2204aartd.jfrog.io/artifactory/api/nuget/choco-dev-local            -u=<alias> -p=<apikey>
	choco source add -n=choco-thirdparty-dev-local -s=https://us2204aartd.jfrog.io/artifactory/api/nuget/choco-thirdparty-dev-local -u=<alias> -p=<apikey>
	```

1. If you are working on integrating with the [Prism project](https://dev.azure.com/slb1-swt/Prism), you will also need to add the BGC Prism artifactory as a nuget source:

   ```
   nuget sources add -Name "artifactory-prism" -Source "https://artifactory.drillops.slb.com/artifactory/api/nuget/nuget-prd-local"
   ```

Note:
- We used to have a 'local' artifactory at `https://packages.kdsc.swt.slb.com/artifactory/webapp/`. This has been decommissioned in favor of the above repository.
- If you are not a developer, your machine might not have NuGet client. Install NuGet cli via Chocolatey ```choco install nuget.commandline```

New comers should request access to the follwing ldap group. Your manager just needs to add you to an LDAP Group then the permissions will be granted automatically
>https://directory.slb.com/query.cgi?alias=Other_drillops_jfrog_users

### Planck-Cli

The `planck-cli `utility is an internal tool intended to help developers managing there development environment. You install it using the command `choco install planck-cli`.

You can have a look [here](./tools/planck-cli.md) to see how to use this utility, or you can type the command: `planck-cli` for a list of all available options.

### RabbitMQ

The following order is important:

1. Setup environment variables with `planck-cli env`.
    - `PLANCK_PRODUCT_NAME` is `drillops` by default. If you need to set it up for ConnectBHA, change the value to `heisenberg`
    - Remember to restart your command prompt before continuing.
1. Setup host file(C:\Windows\System32\drivers\etc\hosts) with `planck-cli hosts`.
1. Setup rabbit configuration with `planck-cli setup-rabbit`.
1. Make sure that erlang is **not** installed or its version is v23.3 or above. There should be only one version of erlang installed, the following command installs the proper version of erlang.
1. RabbitMQ can be installed directly with `choco install rabbitmq-planck`. 
1. Verify the rabbit administrative ui is available on `https://localhost:15672` (username: `planck`, password: `planck`).

#### Troubleshooting RabbitMQ & Erlang installation issues

if any of the following steps cannot be completed due to locked files, restart the machine and retry.

1. uninstall rabbitmq
    1. `cuninst rabbitmq-planck` (remove rabbit installed via chocolatey)
    1. uninstall all rabbitmq versions from Windows Apps & Features.
    1. delete the folder: `C:\Program Files\RabbitMQ Server`and `%appdata%\RabbitMQ`
    1. check if there are existing erlang/rabbit (or rabbitmq-planck) directories under below folders. If yes delete those erlang/rabbit directories:
`C:\ProgramData\chocolatey\lib-bkp\`, `C:\ProgramData\chocolatey\lib-bad\`,  `C:\ProgramData\chocolatey\lib\` and `C:\ProgramData\Schlumberger\Planck\RabbitMQ`
    1. remove the following key from the registry: `HKEY_LOCAL_MACHINE\SOFTWARE\Ericsson\Erlang\ErlSrv\1.1\RabbitMQ`
1. uninstall erlang
    1. `cuninst erlang` (in case it was installed with chocolatey)
    1. uninstall all erlang versions from Windows Apps & Features.
    1. delete all `C:\Program Files\erl{version}` folders.
    1. clear the `ERLANG_HOME` Environment Variable

1. restart the machine (and verify the above)
1. install RabbitMQ: `planck-cli install-rabbit`. <- this should also install the appropriate version of erlang as well.
1. configure rabbit with `planck-cli setup-rabbit` <- it is IMPORTANT to do this EVEN IF THE CERTS ARE ALREADY PRESENT.
1. restart the `RabbitMQ` service if necessary and ensure that it stays 'Running'.
1. verify that the management console is accessible: `https://localhost:15672/#/` (username:`planck`, password:`planck`)
1. verify that the rabbitmq exporter works: `http://localhost:15692/metrics` (note: http [not https])

If after install RabbitMQ service did not appear on Services tab:

1. Open Regedit, find Computer\HKEY_LOCAL_MACHINE\SOFTWARE\Ericsson\Erlang\ErlSrv\1.1\RabbitMQ , delete this folder with all the keys
1. Start Powershell as Administrator
1. Navigate to C:\Program Files\RabbitMQ Server\rabbitmq_server-x.x.x\sbin>
1. Run " .\rabbitmq-service.bat install"
1. Check the Services tab again, now RabbitMQ should be present but nor running, so start it manually

If administrative ui cannot be accessed on browser (Error ERR_SSL_VERSION_OR_CIPHER_MISMATCH - The client and server don't support a common SSL protocol version or cipher suite):

1. Remove ciphers section from `rabbitmq_management` under `C:\ProgramData\Schlumberger\Planck\RabbitMQ\advanced.config`.
1. Check administrative ui again at `https://localhost:15672` (username: `planck`, password: `planck`).

### Powershell 4.0+

1. Ensure Powershell is at least version 4.0 (this will be the case for machines purchased 2020+) 
    You can check the current version using the powershell console:

    ```console
    $PSVersionTable.PSVersion
    ```
	Update if below 4:
	<http://social.technet.microsoft.com/wiki/contents/articles/21016.how-to-install-windows-powershell-4-0.aspx>

1. Set Powershell execution policy to run as administrator. This command needs to be executed only once:

    ```console
    Set-ExecutionPolicy Unrestricted
    ```

### Iris

1. Install iris with the command: `planck-cli install-iris`

    **NOTE: please verify the version to ensure that it is pulled from our artifactory server, as there exists a global iris package on chocolatey.org.**

1. Restart your machine!

**Notes:**

- If you have `caché` installed, [uninstall it](./how-to/uninstalling-cache.md)
- Powershell execution policy must be configured prior to this installation

### SEQ

DrillOps logging is handled through SEQ third party tool. To install it:

1. Run the command: `cinst SEQ`
1. Set the **system**  environment variable: `PLANCK_SEQ_URL = http://localhost:5341`

*Notes:*

- The variable must be at System level, because User environment variables ARE NOT visible to services.
- The default port for SEQ is `5341`.

### Install DrillOps Services

#### Services

Install the services by running planck-cli install command. It requires to define a list of tags for installation, each tag specifies the list of services to be installed. 
If you not sure what kind of environment you're trying to install you can just use `planck-cli install --tags="heisenberg"`. 

*Notes:*

- use `planck-cli --help` or simply `planck-cli install` without any tags to view all the options for your installation.
- once the installation is done, you can upgrade your environment using the command: `planck-cli upgrade`.

#### nginx

Run the command: `planck-cli setup-nginx` to copy the nginx development configuration.

### Prism

To enable PrismGateway connections to Town please install:

- the [aspnet windows runtime hosting bundle](https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-aspnetcore-6.0.1-windows-x64-installer)
- the [.NET Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/runtime-desktop-6.0.1-windows-x64-installer)

For non-Windows users see https://dotnet.microsoft.com/en-us/download/dotnet/6.0

### Install Node.js & Typescript

- Install Node.JS from <https://nodejs.org/en/download/>
- Install Typescript from <http://www.typescriptlang.org>

### Python 2.7

- <https://www.python.org/downloads/> (Do not install Python 3+)

### Karma & Protractor

Note: Depends on Python2

```console
    npm install -g karma
    npm install -g protractor
```

### Visual Studio Settings

- Set NodeJs path in Visual Studio

    Open Visual Studio and go to `Tools -> Options -> Projects and Solutions -> External Web Tools`. Click the `add` button.

    Enter the path to your node installation.
    Typically, Node is installed at `c:\program files\nodejs`.

    ![ ](./attachments/setup-dev-environment/setup-dev-vsnodesetting.png)

### Final checks

Execute the command: `planck-cli status`. no service should appears in red.

Verify that all the services `Slb.Planck.XYZ.ABC` are running in the `task manager > services` 

Check that you can see the DrillOps page @ localhost.
