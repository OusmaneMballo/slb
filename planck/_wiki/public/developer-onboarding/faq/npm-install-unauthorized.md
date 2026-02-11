# npm install returns Unauthorized

When building your plugin Front-End you may experienced an `Unauthorized 401` error message. This is certainly due to the fact that your Azure DevOps Personal Access Token (`PAT`) has expired.

To refresh it you should just need to type the command: `vsts-npm-auth -config .npmrc` from the `web` folder of your plugin.

If the command fails you can try to add the `force` option with `vsts-npm-auth -config .npmrc -F`

You can then check in The Azure Devops web site that your token has been correctly generated. To do so:

1. Go to [Planck repository](https://slb1-swt.visualstudio.com/planck)

1. Click on the `User Settings\Personal access token` menu item.
![PAT menu item](./attachments/devops-pat-menu.png)

1. You will land on the PAT page.
![PAT page](./attachments/devops-pat-page.png)
We recommand to rename the created token to facilitate the administration.

## vsts-npm-auth missing

If the command `vsts-npm-auth` is not recognized it just means you forgot to install it globally.
Just execute the command: `npm install -g vsts-npm-auth` before doing the procedure above.
