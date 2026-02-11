# How to patch a service on HPE or on Azure VM

## Summary
The purpose of this article is explain how to change some services after deploying a given RD in HPE. 
The details for installation are applied also on Azure VM. The difference is on how to connect apps-pi or Heisenberg local services.

## Context
The installation of any new RD (Release Definition) (an example of RD can be found [here](https://wiki.slb.com/pages/viewpage.action?pageId=325103399)), requires the use of [doremi](https://www.doremi.slb.com/) platform. However this platform allow so much flexibility for the user to choose which service to use unlike planck-cli tool used mainly for development. In this article we explain the workaround that we can use to deploy a specific version of a given service, for example  Slb.Planck.Core.Businesses.Service. Note that we don't recommend to apply this procedure for systems deployed for commercial jobs.

## Procedure of upgrading a service

* **Remote Desktop connection to Jump Host:** From the doremi user interface, you can get the IP address of the HPE.
![device-detail](./attachments/hpe/device-detail.png)
Connect through the Remote Desktop to the Jump Host. Note that the port is `5120`. _Connect to account :_ `drillops`

![RDP-image](./attachments/hpe/rdp.png)

* **Remote Desktop connection to AppsPi:** From the jump host connect through remote desktop to the AppsPi. Make sure to know the IP address of the AppsPi. In our example the IP address is 192.168.80.10.
![cmd-image](./attachments/hpe/cmd.png)

Once in the AppsPi VM, launch the explorer by executing a task from the task manager : **explorer++**
![explorer-image](./attachments/hpe/explorer.png)

Go to the folder where you want to copy the package.
![packages-image](./attachments/hpe/packages.png)

* **Download the package from the artifacts repository:** Go to the [artifacts repo](https://us2204aartd.jfrog.io/ui/repos/tree/General/choco-dev-local), and download the package that you want to install.
![repos-image](./attachments/hpe/repos.png)
After downloading, copy the package and paste it in the folder you chose in AppsPi.

* **Stop and uninstall the service:** Using the task manager in AppsPi, stop the service that you want to upgrade. **Note:** Before installing or uninstall a service, stop ApiGateway and ApiHub services.
![services-image](./attachments/hpe/services.png)
From the task manager, launch the PowerShell by typing `powershell`. Uninstall the service using choco command:
```cmd
    choco uninstall Slb.Planck.Core.TubularString.Service
```
![power-shell-image](./attachments/hpe/power-shell.png)
Once the service is uninstalled, launch the installation of the package you want to deploy (make sure to point to the right folder). E.g. `choco install c:\Slb.Planck.Core.TubularString.Service.33.8.5.nupkg`
And now restart `ApiHub` and `ApiGateway` services.