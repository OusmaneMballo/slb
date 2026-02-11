# Faulty plugin block Setup page

if you're plugin cannot be loaded and kind of block the **Setup** page, you may want to uninstall it manually.

![load spin](./attachments/very-long-plugin-load.png)

The framework will ultimately detect the problem, but the timeout is rather long.
Moreover if you set the **displayOrder** at 1 in the plugin **manifest.json**  it can be very annoying.

To force the uninstallation of a plugin you can.

- Stop all the services using 'planck-cli stop'' command.
- Delete your plugin folder located in 'C:\ProgramData\Schlumberger\Planck\PluginRegistry'.
- Edit the file  'C:\PlanckData\Services\Slb.Planck.Core.Identity.Service\plugins.db.json'' to remove the section corresponding to your plugin
```json
    {
      "Details": {
        "Slb.Planck.Modbus.Plugin": {
          "Name": "Slb.Planck.Modbus.Plugin",
          "SourceUrl": null,
          "Status": "Enabled",
          "Port": 10500,
          "Message": "",
          "Source": "_local",
          "Type": "ThirdParty",
          "Misc": {
            "TempFolder": ".I5OqxMJPFna"
          }
        }
      },
      "AutoDeployProcessedPlx": {}
    }
```

- restart the services with `planck-cli start`.
