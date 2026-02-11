# Planck plugin launcher (PPL)

This tool allows to run external plugin as native Planck service/plugin. 

## What it actually does 

It simulates installation of a native plugin, run the plugin and attaches it to debugger. Here are the steps:

1. Copies manifest file to Plugin Registry (`C:\ProgramData\Schlumberger\Planck\PluginRegistry`).
1. Adds plugin registration to `PlanckConfiguration.json` (`C:\ProgramData\Schlumberger\Planck\PlanckConfiguration.json`)
1. Restart Identity and ApiGateway service (to pick up new configuration).
1. Attach VS Debugger to the plugin's process.
1. Monitors for the process and cleans up `Plugin Registry` and `PlanckConfiguration.json` once the process has exited

## Parameters

All parameters except `port` are option. If parameters are not provided, the tool determines the output directory, sets `target` as a first executable in it, uses manifest file which can be `manifest.json` or `{PLUGINNAME}.manifest`

| Swith name           | Description           |
|--------------------- | --------------------- |
| `-p`, `--port`       | Required. Plugin port |
| `-t`, `--target`     | Path to Plugin. If no target is specified PPL picks up first executable. |
| `-w`, `--workingDir` | Working directory of the plugin. (optional) |
| `--overwrite`        | Whether to overwrite plugin manifest/configuration if exists |
| `--help`             | Display this help screen. |
| `--version`          | Display version information. |

## How to use

1. PPL requires VisualStudio to be running with administrator permissions.

2. Add new launch profile to `launchSettings.json` as shown below:

```
{
  "profiles": {
    "Run with PPL": {
      "commandName": "Executable",
      "executablePath": "C:\\Planck\\planck-tools\\planck-plugin-launcher\\net48\\ppl.exe",
      "commandLineArgs": "--port=12399"
    }
  }
}
```

use `commandLineArgs` to specify options if required, as shown above.

3. In VisualStudio select recently added profile (`Run with PPL` in our case) and run it. 

## Troubleshooting 

Plugin installation data might not being removed prooperly after debug is over. For example, if the PPL tool has been terminated. In that case, use `--overwrite` flag, run the plugin, wait till it debugger has been attached and exit the process using `Ctrl+C` shoortcut or hit "Stop Debugging (Shift+F5)" button in VisualStudio.
If it doesn't help, check Plugin Registry folder (`C:\ProgramData\Schlumberger\Planck\PluginRegistry`) and planck configuration (`C:\ProgramData\Schlumberger\Planck\PlanckConfiguration.json`) for plugin data.
