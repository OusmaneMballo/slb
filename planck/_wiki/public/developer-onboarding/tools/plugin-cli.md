# Plugin-cli utility

`plugin-cli` is a command line utility to generate functional get-started DrillOps-Rig plugin project. The main goal of this utility is  to:

* Speed up onboarding of the new teams.
* Enforce or propagate coding practices.
* Single place for source of truth.

## Design

![plugin-cli-design](./attachments/plugin-cli-design.PNG)

* **plugin-cli** (main application): The main application is a C# application console.
* **plugin-template**: Is a [dotnet custom](https://learn.microsoft.com/en-us/dotnet/core/tools/custom-templates) template used for the backend generation. `Slb.Planck.Template.Plugin.<master|rd-23-10|rd-24-4>`
* **@sdo/create-plugin**: Handle the generation of the frontend part. It is a NodeJs utility developed by WebArchitecture team.

## Installation

* **Install the Plugin-template:** Before you install the plugin-template, you should know wich RD you will build your plugin (_23.10 rd_, _master_ or _24.04 rd_). In our example we build our plugin on _master rd_.

```cmd
dotnet new install Slb.Planck.Template.Plugin.master
``` 

* **Install the plugin-cli:** 
```cmd
choco install plugin-cli
```

## How to use

### Create a new plugin project

Usage: `plugin-cli new-plugin [options]`

* `--name <name>` [Required]: Your plugin name. Expl: Helloworld.
* `--path <path>`: Path where you want to create your plugin project (*default value: `current working directory`*).
* `--plugin-id <string>`: Id of the plugin (*default value: `slb-<name>-id`*).
* `--port <number>`: the port number for debugging(*default value: `12321`*).
* `--no-frontend <bool>`: If specified, the plugin has only a backend (*default value: `false`*).
* `--include-db <bool>`: If specified a sqlite database skeleton is generated (*Default value: `false`*).
* `--rd <master|rd_23_10|rd_24_04>`: The RD to target (*default value `master`*)

**Notes**:

* If the path folder does not exist it will be created automatically.
* It the path folder exists it must be empty.

Samples:

* Minimal call for backend only plugin `[--no-frontend]`:
```cmd
plugin-cli new-plugin --name Helloworld --path C:\repos\planck\helloworld --no-frontend
```

* Backend without database:
```cmd
plugin-cli new-plugin --name Helloworld --path C:\repos\planck\helloworld
```

* Backend & Frontend with a database `[--include-db]`:
```cmd
plugin-cli new-plugin --name Helloworld --path C:\repos\planck\helloworld --include-db
```

* Target one RD `[--rd]`:
```cmd
plugin-cli new-plugin --name Helloworld --path C:\repos\planck\helloworld --rd rd_24_04
```

* Specify a plugin Id `[--plugin-id]`:
```cmd
plugin-cli new-plugin --name Helloworld --path C:\repos\planck\helloworld --plugin-id slb-automation-helloworld
```

### Generate the plugin `.plx` file locally

Usage: `plugin-cli pack <binariesPath>`

* `binariesPath`: Where the plugin binaries are.

**Notes**:

* the command detects if it is called from `Debug` or `Release` folder and re-build `C#` part accordingly.
* the generated `.plx` can be installed locally through the [Plugins](http://localhost/setup/identity/plugins) Page.

Sample:

```cmd
plugin-cli pack C:\repos\planck\test-plugin\src\test.plugin\bin\Debug\net6.0
```

### Check for plugin-cli updates

You can check if a newer version of the tool is available using the `update-check` command.

Usage: `plugin-cli update-check [options]`
* `--rd <master|rd_23_10|rd_24_04>` the RD to target [default: master]

Sample:

```cmd
plugin-cli update-check --rd master
```
