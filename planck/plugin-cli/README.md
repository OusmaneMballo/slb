# plugin-cli 

Command line tool to generate a DrillOps plugin

This project is a POC for the time beeing.

2 approaches will be tested:

- A simple find and replace mechanism of tags within a predefined template.
- More dynamic build of projects using the existing cli tools (C# & Angular)

## Pending work

| Tasks | Description | Status |
| --- | --- | --- |
| generation phase 1 | backend wit nothing (TBD) | |
| generation phase 2 | add api following openapi | |
| generation phase 3 | add ui part | |
| featureid | generate a unique id per plugin |  |
| icon in manifest | should be the base-64 content of the icon | |
| certificate | create new certificate for the plugin | |
| option for the debugging port | | 
| option for output path for the generation | |


### Arun's remarks

- no readme in plugin
- mininal ref to other APIs. need only
`<PackageReference Include="Slb.Planck.Extensions.Application.Library" Version="30.1.23" />
<PackageReference Include="Slb.Planck.HealthMonitoring.Library" Version="30.3.5" />`

#### manifest
- Icon in manifest: embed the base-64 for the time being
- implemented API (This shouldn't be the id of the plugin.. it should be the id of whatever interface they want to implement. Could be an interface they didn't define.)
- do not duplicate the key
- remove platforms 
- featureid: maybe we create a new one in the format: <id-from-manifest>:page. So if the plugin I created is called myplugin, the feature id would be myplugin:page. it's important that all feature IDs are globally unique in the system.

#### General

Some thoughts

It would be nice to model our cli on the dotnet cli . Wherever possible, I would use dotnet cli commands  instead of depending on templating. I'm sure we will have to have some level of templating, but I would try to keep it to a minimum. Reasoning:

- It's going to be a pain to keep templates up to date as the system evolves.
- Upgrading things like .net framework versions or updating nuget packages to the latest will be very simple if we depend on dotnet cli
- dotnet cli has a wide variety of tools  we can use to extend our cli capabilities in the future.

We should follow the new OpenAPI pattern instead of the "old" "Messages" library pattern. So I don't think we should create a .Messages library by default.
I don't think we should create the .Domain library. That was only done as a POC to test something else. We just need the .Plugin project.
I don't think we should generate the frontend code unless specified (should be a cli option). There are many plugins that are backend only.
I would try to make each command as granular as possible (within reason).. Similar to the way planck-cli is designed. So you can have commands like

- cli new plugin -id myplugin -name Slb.Planck.MyPlugin <other-required-stuff>
- cli add api -id MyApi - Creates new csproj files and follows new OpenAPI pattern
- cli implement-api -id MyApi - creates controller for API, and adds necessary entry in manifest
- cli add ui - creates ui scaffold
- cli generate-certs, and it will generate new certs, and update the manifest for you. This would be useful when creating the certs the first time and when the certs expire and you want to generate a new one.

I know this is just the first attempt, so take my comments with a grain of salt 😃
The main thing I don't like with the current approach is, even if I use this tool to auto generate the skeleton, I still have to know which pieces to delete.

- If I don't need any UI, I have to delete the web folder.. then I have to go to the manifest and delete the ui section
- If I don't need to expose any APIs, I have to know to manually delete the .Messages library. Then I have to go and delete the controllers.
- The manifest is still filed with details I need to manually update (tags, ui feature IDs, public key, etc.)

So if we still need to do this manual work, should we just create a skeleton plugin that just has the most basic structure (your Template folder)... and then ask developers to copy that one and change the stuff that needs to be changed?

Let me know your thoughts! 😃