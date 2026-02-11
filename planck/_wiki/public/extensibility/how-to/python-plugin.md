# Python Plugins

## Architecture

![python plugin](./attachments/python-plugin.png)

C# and Python do not have any native way to communicate. We could either:

- [a] create Python versions of all messaging libs and need to support any API changes.
- [b] have a C# process that does all the communication with the rest of DrillOps and communicate with a Python process via a simple web API.

Given the maintenance difficulties of [a], we are opting to go with approach [b].

## Project structure

```
component-name
|- py: Python files
|- src: c# files
|- web: (if needed) frontend files
```

### Python project

- Should work with any recent python version (3.7+)
- FastAPI info:
  - server.py hosts a very simple [FastApi](https://fastapi.tiangolo.com/) endpoint
  - In a real-world example, the API will need models for serializing/deserializing data. Examples: [LH](https://slb1-swt.visualstudio.com/Planck/_git/planck?path=/ext-linerhanger-plugin/py/server/app/basemodels.py), [RTHA](https://slb1-swt.visualstudio.com/Planck/_git/planck?path=/real-time-health-analyzer/py/rtha_python_service/api_server/models.py)
  - Handy tool to generate the models from JSON: <https://jsontopydantic.com/>
- pyInstaller info:
  - pyInstaller compiles the python script into an executable and associated libraries.
  - The project will initially not have a .spec file, but one will be generated the first time pyinstaller runs.
    - `pyInstaller .\main.py --onedir --clean --name ext-py-demo-plugin --add-data "VERSION;." -y`
  - This will create the `ext-py-demo-plugin.spec` file, so subsequently you can just use:
    - `pyInstaller .\ext-py-demo-plugin.spec -y`

Setting up python for the first time

- Install it: `choco install python`
- Restart your shell/cmd prompt
- Suggestion - create a virtual environment in the `py` dir. This will install the dependencies to a local folder (.venv) and not pollute your user/system packages:

```cmd
python -m venv .venv
.venv\Scripts\Activate
python -m pip install -U pip wheel
pip install -r requirements.txt
```

- When you reopen your shell prompt, you will need to call `.venv\Scripts\Activate` again to activate the venv
- To run the server: `python server.py --httpPort 8118`
- Once it's running, Swagger docs will be hosted here: <http://127.0.0.1:8118/docs>

### C# project

- csproj must have a .Plugin suffix in order for the build pipeline to package it as a plx
- << TODO: info about webapi calls >>

### Azure Pipeline build info

- [build.yaml](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/_config/build.yaml)
- Create a component using the `build-python-plugin.yaml` template. Examples: [LH](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/_config/build.yaml&version=GBmaster&line=129&lineEnd=145&lineStartColumn=1&lineEndColumn=23&lineStyle=plain&_a=contents), [RTHA](https://dev.azure.com/slb1-swt/Planck/_git/planck?path=/_config/build.yaml&version=GBmaster&line=597&lineEnd=613&lineStartColumn=1&lineEndColumn=24&lineStyle=plain&_a=contents)
- The `build-python-plugin` template will build the C#, Python, and web part of the component, and package them in a plx file. This plx will be both uploaded to Artifactory and attached to the build pipeline results.
- Comments describing specific fields:

```yaml
- template: build-python-plugin.yaml
  parameters:
    job_name: real_time_health_analyzer
    component: real-time-health-analyzer
    pluginStoreBaseUrl: ${{ parameters.pluginStoreBaseUrl }}
    codeSigning: ${{ parameters.codeSigning }}
    allowSonarQubeAnalysis: 'false'
    npmrcPath: 'web/.npmrc'
    pkgjsonPath: 'web'
    build_app: true  # use PyInstaller to build it to an exe
    app_name: rtha-python-service # the name for the py exe
    app_package_name: rtha-python-service # the name for the zipped package (will see this in artifactory)
    app_entry: rtha-python-service.spec # either a .spec or .py file used as the entrypoint
    app_path: rtha_python_service # path within the component's py/ folder
    app_single_exe: true # build it to a single exe, or into a directory. Single exe takes longer to startup, as it unzips first
    python_version: 3.9 # Python version to install. Can be either major.minor or major.minor.patch
    pylint_min_score: 0 # ideally this should be much greater than 0 :)
```
