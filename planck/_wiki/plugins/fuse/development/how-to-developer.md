# How to setup a developer machine

## Front End: RO.View.FuseApp

The Front End project is in the Git Repository [RO.View.FuseApp](https://dev.azure.com/slb1-swt/Prism/_git/RO.View.FuseApp).

### npm authentication

The .npmrc file for the front end needs the environment variable `PRISM_NPMRC_PWD` to be defined.
To set this environment variable you can follow the `Other` procedure explained [here](https://dev.azure.com/slb1-swt/Prism/_artifacts/feed/PrismLibrary/connect).

First generate your PAT token. `Packaging (Read & Write)`

![PAT](../../../.attachments/plugins/fuse/development/how-to-developer/azure-pat.png).

Then use the node command in `Step 3` to generate the token.

Copy Paste the generated token into the `PRISM_NPMRC_PWD` environment variable.

Once this is done you can execute the `npm install` command for the front end project.  

## Back End: RO.Service.Fuse

The Back End project is in the Git Repository [RO.Service.Fuse](https://dev.azure.com/slb1-swt/Prism/_git/RO.Service.Fuse).

### nuget feed

nuget packages for PRISM projects are not available from `JFrog` artifactory but from `Azure DevOps Artifacts`.

You must connect to the `PrismLibrary` feed to be able updating some nuget packages. To connect to this feed follow the procedure described [Here](https://dev.azure.com/slb1-swt/Prism/_artifacts/feed/PrismLibrary/connect). This will create the `PrismLibrary` Package Source into your Visual Studio.

![PAT](../../../.attachments/plugins/fuse/development/how-to-developer/nuget-feed.png).

### MongoDB Credentials

When you execute the backend on a developer machine it needs to connect to the MongoDB database hosted on the cloud.
In order to establish the connection you need to specify 2 environment variables (contact dev team for the values):

- KeyVaultClientId
- KeyVaultClientSecret

#### Maintenance script

A powershell script is available to manage the MongoDB database. Details can be found [Here](/_misc/fuse/Fuse.DML/README.md).

### Swagger Local Execution

When you launch the backend a local swagger page is launched. Before being able to execute APIs, you need to authenticate using a token.
to get a token you can:

1. Go to [Fuse INT App](https://evt.nam.drillops.slb.com/fuse).
1. Find any api call in console
1. Copy the whole Authorization token (with the `Bearer` word)

![copy token](../../../.attachments/plugins/fuse/development/how-to-developer/token-copy.png).

1. copy this whole token into the Authorization dialog of Swagger

![paste token](../../../.attachments/plugins/fuse/development/how-to-developer/token-paste.png).

### Swagger Global Execution

Once the backend is deployed you can also have access to its own [INT Swagger](https://int-aks03-rcis-nginx.westus.cloudapp.azure.com/intro-Fuse-1/swagger/index.html) page.

### Logs

Fuse backend logs are described [Here](./fuse-logs.md)
