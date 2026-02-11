# planck-cli utility

The `planck-cli` command line tool is the tool you want to use as a developer.

![planck-cli](./attachments/planck-cli.png)

## How-to Use

To install on your development machine use the comand: `choco install planck-cli`.

`planck-cli` must always be used in a prompt with `Administrator` rights.

To list all the available options just type: `planck-cli` without parameter or `planck-cli help`.

Each time you execute a `planck-cli` command it will automatically check if a newer version is available and will tell you.

### On a commercial branch

`planck-cli` is part of the `Planck` mono repository.

If you are developing on a commercial branch (such as `release/24.04`), you need to ensure that you stay with a version of `planck-cli` that is compatible with the commercial branch.
<span style="color:red">No more `choco upgrade planck-cli` in that case</span>.

To install a lower version of planck-cli, you can use a command such as: `choco install planck-cli -y --version 34.5.30 --allow-downgrade --no-progress`

The table bellow list the version of `planck-cli` that should be used to work on a commercial branch:

| DrillOps branch | planck-cli version |
| --- | --- |
| master          | latest (35.x.y) |
| release/24.04   | [34.5.30](https://us2204aartd.jfrog.io/ui/repos/tree/General/choco-dev-local/planck-cli/planck-cli.34.5.30.nupkg)  |
| release/23.10   | [33.5.4](https://us2204aartd.jfrog.io/ui/repos/tree/General/choco-dev-local/planck-cli/planck-cli.33.5.4.nupkg)  |
| release/23.04   | [32.4.4](https://us2204aartd.jfrog.io/ui/repos/tree/General/choco-dev-local/planck-cli/planck-cli.32.4.4.nupkg) |
| release/22.10   | [30.3.29](https://us2204aartd.jfrog.io/ui/repos/tree/General/choco-dev-local/planck-cli/planck-cli.30.3.59.nupkg) |
| release/22.02   | [28.3.32](https://us2204aartd.jfrog.io/ui/repos/tree/General/choco-dev-local/planck-cli/planck-cli.28.3.32.nupkg) |

## Usefull commands

If you are a new user of `planck-cli` here are some usefull commands to troubleshoot your environment.

### Sync your environment

- `planck-cli upgrade`: to get the last environment from `master` branch. To be used without moderation. Every day is Good. Once a week is OK ...
- `planck-cli env`: If you think you messed up you environment variables.

### Backend Status

- `planck-cli status`: Tells you which Back End Services are running or not.
- `planck-cli scan`: Scan for some know problems and tell you how to fix them.

### FrontEnd Status

- `planck-cli setup-nginx`: If your [localhost](https://localhost) it blanck or with some nginx error.
- `planck-cli proxy type="heisenberg"`: if you have difficulties to loggin.
- `planck-cli create-user`: if you have access to nothing.

### Miscellaneous

- `planck-cli stop` / `planck-cli start` / `planck-cli restart`: if you have a doubt about the health of your services.
