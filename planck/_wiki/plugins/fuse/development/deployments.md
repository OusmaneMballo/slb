# Deployments

As of today the default build on the pipeline will publish both services on `INT` environment.

When you want to publish a valid version of either the Front-End or the Back-End to `DEMO` you need to.

## Step-1

Create a git tag on a commit you want to push.

Go to the [tags](https://dev.azure.com/slb1-swt/Prism/_git/RO.View.FuseApp/tags) page.

![new tag](../../../.attachments/plugins/fuse/development/deployments/new-tag.png)

Click on the `New Tag` button

Define a tag with the syntax: `release-x.x.x`.

The number should match:

- Fuse Front-End: The version attribute of the [package.json](https://dev.azure.com/slb1-swt/Prism/_git/RO.View.FuseApp?path=/package.json) file of the project.
- Fuse Back-End: The AssemblyFileVersion specified in the [SharedAssemblyInfo.cs](https://dev.azure.com/slb1-swt/Prism/_git/RO.Service.Fuse?path=/SharedAssemblyInfo.cs) file of the project.

## Step-2

Wait for a build that will be triggered by that tag, Or launch a build on this tag.

Once the build is finished, ensure the new release package is available at `https://artifactory.drillops.slb.com/ui/repos/tree/General/nuget-it-local/RO`:

- Fuse Back-End: `https://artifactory.drillops.slb.com/ui/repos/tree/General/nuget-it-local/RO/Slb.Prism.RO.Service.Fuse`
- Fuse Front-End: `https://artifactory.drillops.slb.com/ui/repos/tree/General/nuget-it-local/RO/Slb.Prism.RO.View.FuseApp`

## Step-3

Go to `https://cd.drillopstown.slb.com/view/NewDeployServiceJobs/job/NewSyncEnv.NonPrd`

Sign in to the Jenkins system (using only the name not the email address)

Click "Build with Parameters". See below pic for configuration
![Deploy](../../../.attachments/plugins/fuse/development/deployments/deploy.png)

Click build to trigger deployment

Check if the right version is deployed here, `https://163.184.146.65:9000/workItem/release` under RO scope
