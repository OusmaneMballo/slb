# Fuse

![Design](../.attachments/plugins/fuse/fuse-design.png).

## Structure

### Fuse App

Fuse application is hosted on [PRISM](https://dev.azure.com/slb1-swt/Prism) Azure DevOps project. 2 Repositories are available:

- [RO.Service.Fuse](https://dev.azure.com/slb1-swt/Prism/_git/RO.Service.Fuse) repository: Backend
- [RO.View.FuseApp](https://dev.azure.com/slb1-swt/Prism/_git/RO.View.FuseApp) repository: Frontend for fuse

### Plugin store

Plugin artifacts (`.plx`) are stored on `JFrog/Artifactory`. DrillOps-Rig have access to them through  

- [RO.Service.AppStore](https://dev.azure.com/slb1-swt/Prism/_git/RO.Service.AppStore) repository: Plugin Store Backend

For the time being the system is deployed on the INT test URL: `https://evt.nam.drillops.slb.com/fuse`.

## Developer environment

To setup you developer machine please have a look [here](./fuse/development/how-to-developer.md).

For details about the eMail notification system used in Fuse have a look [here](./fuse/development/notifications.md).

For a list of all the different URLs used for Fuse project look [here](./fuse/development/useful-urls.md).

Some Azure secrets have been defined as explained [here](./fuse/development/fuse-secrets.md).

## Notes

`RO.View.Fuse` repository shoud be deleted (obsolete).
