# Choco package installation and troubleshooting

## choco error code 1073 when installing package

If the the `choco sources` are correctly configured, the cmd `choco upgrade packageName` should download the latest package from its source and placed in the folder `C:\ProgramData\chocolatey\lib`

If for any reason the installation fails, try inspecting the folder `C:\ProgramData\chocolatey\lib-bad` and see if the package is there.

Try stopping all services and try `choco uninstall packageName`. If the package appears as not installed and not listed when you run `choco list -l`, the uninstallation will fail. Past occurences of error code 1073 when installing the choco package `Slb.Planck.Cementing.CemOps.Service` were fixed by doing the following steps.

- Go to `C:\ProgramData\chocolatey\lib-bad` folder and locate the package.
- Delete the file `.chocolateyPending` inside the package folder
- Cut and paste the entire package folder to `C:\ProgramData\chocolatey\lib`
- Run `choco unistall packageName`
- Run `choco install packageName`

## choco error of not finding package in sources when using the ConnectBHA image

The version of chocolatey shipped along with the Connect BHA installation is v0.10.11 as of Heisenberg version 23.10.
If after adding choco sources, packages are set to not be found, try upgrade chocolatey to the newest version.

`choco upgrade chocolatey`

This problem was noticed when trying to install `planck-cli` in the freshly configured ConnectBHA machine. After installing version v0.10.15, the `planck-cli` choco package was found and installed correctly.

## choco does not see existing package anymore

- The command `choco list` does not report an existing service anymore.
- choco cannot install or uninstall is `non existing` service.

To solve this issue you can try to:

1. Stop all services `planck-cli stop`
1. Ensure the faulty service is really stopped: `sc.exe stop Slb.Planck.My.Service`
1. Delete the service: `sc.exe delete Slb.Planck.My.Service`
1. You may want to delete remaining data of the faulty service in `C:\Planck\Services` and `C:\PlanckData\Services`.
1. reinstall the service: `choco install Slb.Planck.My.Service`.

You should now be back to normal.
You can double check using the command: `choco list`.
