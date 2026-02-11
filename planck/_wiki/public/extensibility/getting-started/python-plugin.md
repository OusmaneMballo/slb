# Adding a Python module to a plugin

## Python Module Software Architecture

Plugins have to be written in C#, but they can interact with Python modules.

It is possible to design a plugin with a minimalist C# core (pre-written), which would interact with a Python module, in which all the logic would be located. This type of architecture allows programmers with Python knowledge to contribute to DrillOps.

![Python architecture](./attachments/python-architecture.png)

The purpose of this tutorial is to add a python module to a plugin. For this tutorial we will use the Helloworld-Plugin and we will cover:

1. Implementation of a python module API
1. Use of the python module API in a C# app
1. Host the python module in C#
1. Set up the Azure Pipeline build for the python module

## Getting started

Install python if it not yet installed: `choco install python`

Create a new folder named `py` in your plugin area `\\planck\yourPluginName-plugin`

Create a `.gitignore` file in `\\planck\yourPluginName-plugin` folder and paste the following code:

```TXT
.*/
*.egg-info/
build/
dist/
pip-wheel-metadata/
venv/

.coverage
coverage.xml
*.pickle
*.pyc
*.tar.gz

!.vscode 
```

Go to in the `py` folder and create these files

- server folder
- A MANIFEST.in file
- A pyproject.toml file
- A README.md file
- A requirements.txt file
- A setup.cfg file
- A setup.py file
- A VERSION file

![Python files](./attachments/python-files.png)

### File: file MANIFEST.in

In the `MANIFEST.in` file, paste the following lines:

```TEXT
include  README.md
include VERSION
```

### File: pyproject.toml

In the `pyproject.toml` paste the following code:

```TEXT
[build-system]
requires = [
    "setuptools<60.0.0",
    "wheel"
]
build-backend = "setuptools.build_meta"
```

### File: requirements.txt

In the `requirements.txt` file paste the following code:

```TEXT
fastapi
uvicorn
pydantic>=1.8.2
configargparse
# Dev/Test Dependencies
pyinstaller
```

### File: setup.cfg

In the `setup.cfg` file paste the following code (chance the values of name, author and author_email attributes):

```TEXT
[metadata]
name = ext-py-helloworld-plugin
version = file:VERSION
author = Ousmane Mballo
author_email = omballo@slb.com
classifiers =
    Development Status :: 2 - Pre-Alpha
    Intended Audience :: Developers
    License :: Other/Proprietary License
    Natural Language :: English
    Topic :: Scientific/Engineering
description = DrillOps Helloworld Plug-in WebAPI Python Server
long_description = file:README.md
long_description_content_type = text/markdown
keywords =
    python
    drillops
    plugin

[options]
install_requires =
    uvicorn
    fastapi
    pydantic>=1.8.2
    configargparse
python_requires = >= 3.7
include_package_data = True
packages = find:

[options.extras_require]
dev =
    mypy
    pylint
    pytest
    pytest-asyncio
    pytest-cov
    safety
    twine

[options.entry_points]
console_scripts =
    server = main:main

[tool:pytest]
junit_family = xunit2
```

### File: VERSION

In the `VERSION` file put the version of your plugin (for instance `32.2.0`)

## Create a virtual environment and install the dependencies

Open the Vs Code terminal on the `py` directory and type these commands:

```CODE
python -m venv .venv
.venv\Scripts\Activate
python -m pip install -U pip wheel
pip install -r requirements.txt
pyInstaller .\main.py --onedir --clean --name ext-py-helloworld-plugin --add-data "VERSION;." -y
```

Create a new file named `__init__.py` in the `py/server` folder and paste the following code:

```PY title="python" linenums="1"
import os
from pathlib import Path

def get_version():
    root_dir = Path(__file__).parent.parent
    version = open(root_dir/ "VERSION", "r").read().strip()
    return version

__version__ = get_version()
```

Create a new file named `server.py` in the `py/server` folder and paste the following code:

```PY title="python" linenums="1"
from fastapi import FastAPI
from fastapi.exception_handlers import (
    http_exception_handler,
    request_validation_exception_handler
)
from fastapi.exceptions import RequestValidationError
from fastapi.middleware.cors import CORSMiddleware
from starlette.exceptions import HTTPException as StarletteHTTPException
app = FastAPI()
app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=["*"],
    allow_methods=["*"],
    allow_headers=["*"]
)

@app.exception_handler(RequestValidationError)
async def validation_exception_handler(request, exc):
    print(f"Invalid data sending!: {exc}")
    return await request_validation_exception_handler(request, exc)

@app.get("/helloworld/py")
async def root():
    return {"message": "Hello World python module!"}
```

Now create a new file file main.py in py folder and paste this code:

```PY title="python" linenums="1"
import uvicorn
from webapp import server
from configargparse import ArgumentParser

class Arguments:
    def __init__(self):
        parser = ArgumentParser()
        parser.add_argument("--httpPort", dest="port", type=int, required=True)
        args = parser.parse_args()
        self.port = args.port

def main():
    args = Arguments()
    uvicorn.run(server.app, host="127.0.0.1", port=args.port, log_level="info")

if __name__ =="__main__":
    main()
```

Open your Vs code terminal, make sure you are in your virtual env (.venv) PS `\\planck\ext-helloworld-plugin\py`> and type this command: `python .\main.py –-httpPort 8228`

**Note**: If you are note in the virtual env, you must tlaunch it using the command: `.venv\Scripts\activate`

Open your browser and search this url: `http://127.0.0.1:8228/docs`

![Python request](./attachments/python-request.png)

## Create a base Model

In `py/server/` folder, create a new `app` folder, and in this folder:

Create a new file `__init__.py`.

Create a file named `baseModels.py` and in this file, paste the following code:

```PY title="python" linenums="1"
from pydantic import BaseModel

class IParams(BaseModel):
    a: int
    b: int
    c: int

class IDoubleSolution():
    X1: int
    X2: int

class IUniqueSolution():
    X0: int
```

Create another file named `compute.py` where we go to create a simple function that will solve a quadratic equation and return the solution. 
In this file paste the following code:

```PY title="python" linenums="1"
from math import sqrt
from .baseModels import IDoubleSolution, IUniqueSolution

class Compute:

    def resolverEquationScndDegree(self, a: int, b: int, c: int):
        
        if(a == 0):
            return -c/b

        d = (b**2)-(4*(a*c))
        if(d < 0):
            return "No solution"

        if(d == 0):
            uniq_solution = IUniqueSolution()
            uniq_solution.X0 = (-b / (2 * a))
            return uniq_solution
        
        double_solution = IDoubleSolution()
        double_solution.X1 = (-b - sqrt(d)) / (2 * a)
        double_solution.X2 = (-b + sqrt(d)) / (2 * a)

        return double_solution
```

Now open the `server.py` file, and add these importations:

```PY title="python"
from .app.baseModels import IParams
from .app.compute import Compute
```

Add the following end-point to call our `resolverEquationScndDegree()` function:

```PY title="python" linenums="1"
@app.post("/helloworld/py")
async def getSolution(request: IParams):
    
    computation = Compute()
    result = computation.resolverEquationScndDegree(request.a, request.b, request.c)

    return result
```

Open your Vs code terminal, make sure you are in your virtual env (.venv) PS `\\planck\ext-helloworld-plugin\py`> and type the command: `python .\main.py –-httpPort 8118`

**Note**: If you are note in the virtual env, you must activate it with the command `..venv\Scripts\activate`

Open your browser and search this url: `http://127.0.0.1:8118/docs`.

![Python request 2](./attachments/python-request-2.png)

## Summary

In this section, we have created:

- A simple python module
- A virtual environment
- Expose two end-points

---

## Call your python module from your c# application

Go to in your c# application and create a new folder named `Services`. In this folder:

Create an interface `IComputation.cs` and paste this following code:

```C# title="C#"
public interface IComputation
{
    Task<string> GetMessageAsync();
    Task<string> ResolverAsync(Params request);
}
```

Create an new class named `LocalCompute.cs` and implement the `IComputation` interface:

```C# title="C#" linenums="1"
using Slb.Planck.Helloworld.Controllers;

public class LocalCompute : IComputation
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger _logger;

        public LocalCompute( ILogger logger)
        {
            _httpClient = new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:8228/") };
            _logger = logger;
        }

        public async Task<string> GetMessageAsync()
        {
            try
            {
                var res = await _httpClient.GetAsync($"helloworld/py");

                var message = await res.Content.ReadAsStringAsync();
                return message;

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return ex.Message;
            }
        }
        public async Task<string> ResolverAsync(Params request)
        {
            try
            {
                var serializedObject = JsonConvert.SerializeObject(request);
                var res = await _httpClient.PostAsync($"helloworld/py", new StringContent(serializedObject, Encoding.UTF8, "application/json"));
                res.EnsureSuccessStatusCode();
                var result = await res.Content.ReadAsStringAsync();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return ex.Message;
            }
        }
    }
```

Now on your controller folder, create a new file `ComputationController.cs`

Paste this following code on the `ComputationController.cs` file:

```C# title="C#" linenums="1"
namespace Slb.Planck.Helloworld.Controllers
{
    [ApiController]
    [Route("api/computation")]
    public class ComputationController : ControllerBase
    {        
        private readonly IComputation _computeService;
        public ComputationController(IComputation computation)
        {
           _computeService= computation;

        }
          [HttpGet("message")]
        public async Task<ActionResult<string>> GetMessage()
        {
            try
            {   var message = await _computeService.GetMessageAsync();
                return Ok(message);
             }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPost("resolver")]
        public async Task<ActionResult<string>> resolverEquationScndDegree(Params request)
        {
            try
            {                
                var result = await _computeService.ResolverAsync(request);

                return Ok(result);
            } catch (Exception ex) { return BadRequest(ex.Message); }

        }

}

public class Params { public int a { get; set; } public int b { get; set; } public int c { get; set; } } }
```

Go to `Program.cs` file and add the dependency injection:

```C# title="python"
builder.Services.AddSingleton<IComputation, LocalCompute>();
```

Run your c# application and try to call the new endpoint. Make sure your python module is running on `127.0.0.1:8228`.

![API test](./attachments/python-api-test.png)

## Summary

In this section, we have:

- Created a new interface and an implementation class
- Created a new controller file
- Used the HttClient class to call our python module
- Exposed two end-points to return the python module computation results

---

## Hosted python module in C#

In your C# app create a new file `config.json` and add this code in this file:

```JSON   title="JSON"
{
  "HostServiceSupervisor": {
    "PythonAppName": "ext-py-helloworld-plugin",
    "PythonAppPath": "py-bin\\ext-py-helloworld-plugin\\ext-py-helloworld-plugin.exe",
    "PythonAppWorkingDir": "py-bin\\ext-py-helloworld-plugin",
    "PythonAppPort": 8228
  },
  "LocalHostServiceSupervisor": {
    "ServiceUrl": "http://localhost:8228/",
    "RequestTimeout": "0:0:10"
  }
}
```

In Visual Studio right click on `config.json` file properties and apply the folowing changes:

![Build action](./attachments/python-buildaction.png)

Go to on the Services folder, create a new class named `HostService.cs` and past the code:

``` C# title="C#" linenums="1"
internal class HostService : BackgroundService
    {
        public sealed class Options
        {
           
            public string PythonAppName { get; init; } = string.Empty;
            public string PythonAppPath { get; init; } = string.Empty;
            public string PythonAppArgs { get; init; } = string.Empty;
            public string PythonAppWorkingDir { get; init; } = string.Empty;
            public int PythonAppPort { get; init; } = 8228;
        }

        private readonly Options _options;
        private readonly ILogger _logger;
        private const int Period = 5 * 1000;

        public HostService(IOptions<Options> options, ILogger logger)
        {
            _options = options?.Value ?? new();
            _logger = logger;
        }



        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    try
                    {
                        await Supervise(stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "error in {class}: {errorMsg}", nameof(HostService), ex.Message);
                    }

                    await Task.Delay(Period, stoppingToken);

                }
                catch (OperationCanceledException)
                {
                    _logger.LogDebug($"stopping {nameof(HostService)}!");
                    break;
                }
            }

            StopPythonApp();
        }

        private async Task RunPythonApp(CancellationToken stoppingToken)
        {
            var process = Process.GetProcessesByName(_options.PythonAppName);

            // stop if a weird number of instances are running.
            if (process.Length > 2)
                StopPythonApp();

            if (process.Length != 0) return; 
            // launch pythonApp
            var processStartInfo = new ProcessStartInfo
            {
                FileName = _options.PythonAppPath,
                Arguments = $"--httpPort {_options.PythonAppPort}",
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Normal,
                WorkingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _options.PythonAppWorkingDir),
            };
            Process.Start(processStartInfo);

            _logger.LogInformation($"launched {_options.PythonAppName}!");
            await Task.Delay(1000, stoppingToken);
        }

        private void StopPythonApp()
        {
            try
            {
                var processes = Process.GetProcessesByName(_options?.PythonAppName).OrderByDescending(p => p.WorkingSet64).ToList();
                if (processes.Count == 0)
                    return;

                _logger.LogInformation($"stopping {_options?.PythonAppName}");
                foreach (var process in processes)
                {
                    process.Kill();
                }
            }
            catch (Exception) { }
        }

        private async Task Supervise(CancellationToken cancellationToken) => await RunPythonApp(cancellationToken);

        public override async Task StopAsync(CancellationToken cancellationToken) => await Task.Run(StopPythonApp, cancellationToken);

        public override void Dispose() => StopPythonApp();
    }
```

In the `Services` folder create an class named `RemoteCompute.cs` and add this code :

```C# title="C#" linenums="1"
 public class RemoteCompute : IComputation
    {
        public class Options
        {
            public static readonly string Name = "HostServiceSupervisor";

            public Uri? ServiceUrl { get; set; }
            public TimeSpan RequestTimeout { get; set; } = TimeSpan.FromSeconds(10);
        }

        private readonly ILogger _logger;
        private readonly HttpClient _httpClient;

        public RemoteCompute(IOptions<Options> options, ILogger logger, HttpClient httpClient)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

            var _options = options?.Value ?? new Options();
            _httpClient.BaseAddress = _options.ServiceUrl;
            _httpClient.Timeout = _options.RequestTimeout;

        }

        public async Task<string> GetMessageAsync()
        {
            try
            {
                var res = await _httpClient.GetAsync($"helloworld/py");

                var message = await res.Content.ReadAsStringAsync();
                return message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return ex.Message;
            }
        }
        public async Task<string> ResolverAsync(Params request)
        {
            try
            {
                var serializedObject = JsonConvert.SerializeObject(request);
                var res = await _httpClient.PostAsync($"helloworld/py", new StringContent(serializedObject, Encoding.UTF8, "application/json"));
                res.EnsureSuccessStatusCode();
                var result = await res.Content.ReadAsStringAsync();

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return ex.Message;
            }
        }
    }
```

Now return on the `program.cs` file and apply these modifications:

```C# title="C#" linenums="1"
var config = builder.Configuration;
config.AddJsonFile("config.json");

builder.Services
#if DEBUG
.AddSingleton<IComputation, LocalCompute>()
#else
    .AddHostedService<HostService>()
    .Configure<HostService.Options>(config.GetSection("HostServiceSupervisor"))
    .AddSingleton<IComputation, RemoteCompute>()
    .Configure<RemoteCompute.Options>(config.GetSection("LocalHostServiceSupervisor"))
    .AddHttpClient<RemoteCompute>()
#endif
    ;
```

## Azure pipeline build infos

Go to ``../_config` folder and open the `build.yaml` (../_config/build.yaml) file on Vs code.

Create a component using the `build-python-plugin.yaml` template. The `build-python-plugin` template will build the C#, Python, and web part of the component, and package them in a `.plx` file. This `.plx` will be both uploaded to Artifactory and attached to the build pipeline results. 
Comments describing specific fields:

```YAML title="YAML" linenums="1"
- template: build-python-plugin.yaml
  parameters:
    job_name: ext_helloworld_plugin
    component: ext-helloworld-plugin
    pluginStoreBaseUrl: ${{ parameters.pluginStoreBaseUrl }}
    codeSigning: ${{ parameters.codeSigning }}
    allowSonarQubeAnalysis: 'false'
    npmrcPath: 'web/.npmrc'
    pkgjsonPath: 'web'
    build_app: true  # use PyInstaller to build it to an exe
    app_name: ext-py-helloworld-plugin # the name for the py exe
    app_package_name: ext-py-helloworld-plugin # the name for the zipped package (will see this in artifactory)
    app_entry: ext-py-helloworld-plugin.spec # either a .spec or .py file used as the entrypoint
    app_path: webapp # path within the component's py/ folder
    app_single_exe: false # build it to a single exe, or into a directory. Single exe takes longer to startup, as it unzips first
    python_version: 3.7 # Python version to install. Can be either major.minor or major.minor.patch
    pylint_min_score: 1 # ideally this should be much greater than 0 :)
```

Create un Pull Request and the Planck pipeline will

- build your branch
- generate the .plx file.
- publish it in this Extensions folder in artifactory.

Congratulations! you have added a python module to your plugin.
