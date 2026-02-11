# script to generate DrillOps static documentation web site

## Overview

This tool uses **MkDocs** third party tool to generate a static web site.

## References

[MkDocs web site](https://www.mkdocs.org/)

## How to build 

**MkDocs** requires python to work.
The version used in the build pipeline is **3.9.12**.

### Python installation

To setup a developer machine

Install python version **3.9.12** or greater with virtual env.

Open a **PowerShell** prompt into `\\planck\_docs` folder, and type the following commands:

- `python -m venv .venv`
- `.\.venv\Scripts\Activate.ps1`
- `python -m pip --disable-pip-version-check install --upgrade -e .`
- `python -m pip --disable-pip-version-check install --upgrade pip setuptools wheel`
- `python -m pip --disable-pip-version-check freeze --exclude-editable > requirements.txt`

### How to build localy

Prepare build area: `dotnet run --project ./scripts/mkdocs-builder/src/mkdocs-builder.csproj`

From a prompt in the repository root `//planck` folder

Build: `mkdocs build`

Test: `mkdocs serve`

Final result can be seen on [localhost:8000](http://127.0.0.1:8000/)

### Project organization

The main project file for the documentation is at the root of the repos: [//planck/mkdocs.yml](../mkdocs.yml).

It also uses several sub project files (mkdocs.yml) that are intended to be close from the information that need to be included.
Among them you have:

- [api-businesses-v1](../api-businesses-v1/src/openapi/mkdocs.yml)
- [api-timedata-v1](../api-timedata-v1/src/openapi/mkdocs.yml)
- [wiki/public](../_wiki/public)

Each sub project is responsible for the build of a portion of the documentation and as to be included into the root project.
(inclusion of api-xxx-vn folders are automatic).

## CI/CD Build

The build of the **doc-portal** by the CI/CD system is split in 2 parts.

- First part is run on the **planck** repository using these [yaml tasks](./build-component-job.yaml).
- The goal of this first run is to generate documentation for any given commercial branch (master , release/23.04...)
- The build artifacts are then pushed on the **master** branch of the [planck-doc-portal](https://dev.azure.com/slb1-swt/Planck/_git/planck-doc-portal) repository.
- Then a final build step is performed on **planck-doc-portal** to package the web site and publish it on Azure.
- Once deployed the web site is available on this [Azure web site](https://kind-pebble-0103e9910.3.azurestaticapps.net).

### new RD Build

When a new Release branch (RD) is created you need to initiate the creation of the new branch into the doc portal web site. To do so:

- Go to [Planck](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=5782) Pipeline.
- Click on the `Run Pipeline` button to start a manual build.
- Specify the RD branch you want to run on (i.e. `Release/24.10`).
- Specify `_docs` for the parameter: `components to build`.
- Start the build by clicking the `Run` button.
- Monitor that the build is ok and that `drillops_docs` built successfully.
- Check that [planck-doc-portal](https://dev.azure.com/slb1-swt/Planck/_build?definitionId=21998) Pipeline is trigged and goes to the end.

**Note**: You may have to relaunch `planck-doc-portal` manually.

## Notes

### Local vs hosted

The mkdocs.yml project file is configured for a static web site intended to be hosted.
If you use it on file system you may need to modify some build options. Please refer to the official documentation

### Authentication

The Azure web site is protected by authentication.
To ensure this authentication, the file **staticwebapp.config.json** must be deployed at the root.
In the Azure Portal 2 following variables must be defined to implement authentication redirection:

- AZURE_CLIENT_ID
- AZURE_SECRET_ID
