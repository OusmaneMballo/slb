# Developer Environment

## Tools

Back end developers need to work in a Windows environment. Front end developers can work under MacOS, but need a VM running a properly licensed version of Windows to host the backend services.

A mix of standard tools, libraries and DrillOps components are needed to develop edge plugins. This document will help you setting up the environment of your local computer accordingly.

Some standard development tools are needed to create DrillOps plugins:

- Visual Studio
- VS code
- Git
- Chocolatey
- RabbitMQ
- Iris database
- Windows IIS configured
- PowerShell 4.0+
- Node.js & Typescript

Please follow this [procedure](./setup-dev-environment.md) to install all the components above.

## Repository

All DrillOps-Rig source code is in the `Planck` mono repository. To clone the `Planck` repository on your local machine uses the command: `git clone https://dev.azure.com/slb1-swt/Planck/_git/planck`

## DrillOps on localhost

To install a functional DrillOps environment on your local machine you use `planck-cli` utility

Once the installation is done, the first step is to verify that all DrillOps services are running on your machine:

In a **Powershell** prompt run the command, `planck-cli status` to see the status of all DrillOps services.

![planck-cli status](./attachments/planck-cli-status.png)

They should all be in the `running` state.

Verify in your browser that DrillOps is running on your machine by navigating to the address: [https://localhost/](https://localhost/).
You should see the following root page and log-in with this credentials (Username: `admin`, Password: `slb1234`):

![Admin login](./attachments/admin-login.png)

Now you can create a `dev-role` role.

![dev-role](./attachments/dev-role.png)

Then assign all available permissions to this role.

![dev-role Permissions](./attachments/dev-role-permissions.png)

Finally create a new user with the `dev-role` role.

![New User](./attachments/new-user.png)
