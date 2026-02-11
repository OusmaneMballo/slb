# Services won't start

or My services are stuck in `Starting` state!

Stop all services to identify services which are hung/stuck, then start them up one by one:

## Stop all the services

- Run `planck-cli stop`

For each remaining service (commands in escalating order of brutality):

- In task manager, right-click 'Stop' in the Services tab
- In task manager, kill the process from the Details tab
- If there is a PID (Process ID) shown in task manager Services view, run `taskkill /f /pid target-pid-here`

At this point there's a good chance you murdered it successfully.
If it is still clinging on to life, let's get creative:

- In Services.msc set the service to Manual (or run `sc config Slb.Planck.MyServiceName start=demand` from elevated cmd)
- In Services.msc change the three Recovery options from 'Restart the Service' to 'Take No Action' (or run `sc failure Slb.Planck.MyServiceName actions= "" reset=300`, note the spacing after the `=`)
- Restart computer
- Uninstall the service `choco uninstall myServiceName`
- Uninstall the service `sc myServiceName`
- Pray to the Windows Gods
- Restart computer
- Ask for help in `#core-and-services`
- Message Lucas

## Restart the service

- Reinstall the service if you uninstalled it earlier (`choco install myServiceName`)
- Ensure Iris is running (system tray or `IRIS_c-intersystems_iris` service)
- Start the stuck service again. If it hangs in `Starting` or returns to `Stopped` state check the `seq` and windows Event logs to find out why.
