# Creating your first plugin

The idea behind this tutorial is to create a "hello world" plugin, with back end and front end components.

We will cover:

1. Creation of a new DrillOps plugin from scratch
1. Addition of "features" to the plugin
1. Manual creation of a plx file
1. Installation of the plugin on DrillOps
1. Generation and publishing of a plx file using git and pipelines

## Getting Started

Create a new folder named `ext-YourPluginName-plugin` (example `ext-helloworld-plugin`)

In the `ext-helloworld-plugin` folder, create two new folders `src` and `web`

Open your PowerShell as admin mode and create a new empty `.NET` project (.\ext-helloworld-plugin): :/> `dotnet new sln --name Slb.Planck.Helloworld.Plugin`.

Open this solution file on visual studio, add a new solution folder named misc. In this folder, create a json file named `info.json` and paste the following code:

```JSON
   {
        "serviceName": "Slb.Planck.Helloworld.Plugin",
        "ProjectType": "aspnetcoreapp",
        "choco": "standard",
        "unitTestDlls": "*",
        "MSBuildVersion": "17",
        "version": "{{release}}.1.0"
    }
```

Right click on the solution and add a new project->Class Library give it the name `Slb.Planck.Helloworld.Plugin`. It has to be in the `src` subfolder.

In the new project library, right click and select `Manage Nuget packages`

Change the package source `nuget.org` to `nuget-dev-local`.

The minimum packages you need are:

- Slb.Planck.Core.Quantities.Messages
- Slb.Planck.Core.UnitConverter.Library
- Slb.Planck.Extensions.Application.Library
- Slb.Planck.HealthMonitoring.Library
- Slb.Planck.Core.Settings.Messages

Right click on your project class library and add 3 new files: `manifest.json`, `README.md` and `Program.cs`.

In your manifest.json file, paste the following code:

```JSON
{
    "schemaVersion": "2",
    "name": "HelloWorld",
    "id": "slb-samples-helloworld",
    "version": "{{version}}",
    "date": "{{date}}",
    "description": "A simple helloworld! plugin",
    "publisher": "SLB",
    "icon" : "data:image/png;base64,iVBORw0KGgoAAAANSUhEUg...",
    "implements" : [],
    "entryPoint" : "Slb.Planck.Helloworld.Plugin.exe",
    "deploymentTargets": [
        "drillops:23.11.0",
        "heisenberg:23.11.0"
    ]
}
```

*Note*: This is the minimum information you will need in your manifest file to get started with a plugin.

In Visual Studio, right click on `manifest.json` file, go to `File Properties->Advanced->Copy to Output Directory` change the value to `Copy if newer`.

In Visual Studio, right click on `README.md` file, go to `File Properties->Advanced->Copy to Output Directory` change the value to `Copy if newer`.

![Copy if newer](./attachments/copyifnewer.png)

Open your `Slb.Planck.Helloworld.Plugin.csproj` and complete the following informations in the `PropertyGroup` tags:

```
<ImplicitUsings>enable</ImplicitUsings>
<Nullable>enable</Nullable>
<OutputType>Exe</OutputType>
<AssemblyName>Slb.Planck.Helloworld.Plugin</AssemblyName>
<RootNamespace>Slb.Planck.Helloworld</RootNamespace>
<Platforms>AnyCPU</Platforms>
<GenerateDocumentationFile>True</GenerateDocumentationFile>
<NoWarn>$(NoWarn);1591</NoWarn>
<Authors>SLB</Authors>
<Description>Simple Helloworld Plugin</Description>
<Company>SLB</Company>
<Product>Planck</Product>
<Copyright>Copyright © SLB 2023</Copyright>
<Version>1.0.0.0</Version>
<AssemblyVersion>1.0.0.0</AssemblyVersion>
<FileVersion>1.0.0.0</FileVersion>
```

## Create the following folders in the class library project

- Properties
- Controllers
- Resources
- ui

## UI Folder

Create a new file named `readme.txt``.

In Visual Studio, click on `ui/readme.txt` file, go to `File Properties->Advanced->Copy to Output Directory`` change the value to `Copy if newer`.

## Properties Folder

In the properties folder, create a `launchSettings.json` file and paste the following code:
```
{
  "profiles": {
    "Helloworld.Plugin": {
      "commandName": "Project",
      "commandLineArgs": "--console",
      "launchBrowser": false,
      "environmentVariables": {
        "HttpPort": "12390",
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

## Program.cs File

In your Program.cs file paste the following code:

```C#
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

var builder = PlanckApplication.CreateBuilder(args)
    .Setup(new ComponentInfo[]
    {
        new GeneralInfo{
            Name = "Helloworld"
        },
        new ServerInfo
        {
            HttpPort = 12390,
            MvcFilters = new Type[]
            {
                typeof(ModelLoggingFilter),
            },
	        StaticFileOptions = new StaticFileOptions { RequestPath = "/ui", FileProvider = new PhysicalFileProvider(Path.Combine(typeof(Program).Location(), "ui")) },
            SwaggerOptions = new SwaggerOptions {
                XmlCommentsFilePath = Path.Combine(AppContext.BaseDirectory, $"{typeof(Slb.Planck.Helloworld.Program).Assembly.GetName().Name}.xml")
            }
        },
    });

builder.Services.AddCors(options => options.AddDefaultPolicy(
    b =>
    {
        b
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials()
            .SetIsOriginAllowed((host) => true);
        ;
    }));
builder.Services.AddSignalR();
builder.Services.AddHealthStatus();
var app = builder.Build();
app.UseCors();
app.SetupMiddleware()
    .AddSystemEndpoints()
    .Go();

namespace Slb.Planck.Helloworld
{
    public partial class Program { }
}
```

## Controllers Folder

In the Controllers folder, add a new controller file HelloworldController.cs and in this file add the following code:

```C#
namespace Slb.Planck.Helloworld.Controllers
{

    [ApiController]
    [Route("api/helloworld")]
    public class HelloworldController : ControllerBase
    {
        public HelloworldController()
        {
        }

        [HttpGet("message")]
        public ActionResult<Response> GetMessage()
        {
            var response = new Response("Hello! World");
            return Ok(response);
        }
    }

    public class Response
    {
        public string Message { get; set; }
        public Response(string message) => Message = message;   
    } 
}
```

## Describe your API

Go to in README.md file document your API like that:

```
# Helloworld Plugin

A simple helloworld! plugin

## Capabilities

* build & packaging
* documentation
* exposing a custom web api
* serving web pages

### API

api/helloworld:
     GET message
     POST message

### Events

Soon...
```

## Build & Run

Build and run the project, then open your default browser and type the following url: `http://localhost:12390/api/helloworld/message`.

Response expected on your browser: `{"message": "Hello ! World"}`

![Hello World Get Responses](./attachments/helloworld-get-response.png)

Congratulations!
You have created a web api which is returning a message.

## FrontEnd

In this part we will set up the web application side of our plugin

Copy all the content of the `\\planck\ext-todo-plugin\web\` folder and paste it in `.\ext-helloworld-plugin\web`.

Open .\ext-helloworld-plugin\web folder in your Vs Code

Open the `ext-helloworld-plugin\web\tsconfig.base.json` file and update the attribute:

```json
    "paths": {
        "@sdo/feature-pages": ["libs/feature-pages/src/index.ts"],
        "manifest": ["../src/Todo.Plugin/manifest.json"]
    }
```
to
```json
"paths": {
    "@sdo/feature-pages": ["libs/feature-pages/src/index.ts"],
    "manifest": ["../src/Slb.Planck.Helloworld.Plugin/manifest.json"]
}
```

Open the Vs Code terminal and run the following commands: `npm install`. (If you still have some errors, reload your Vs Code)

Now open the `package.json` file. Replace all `todo` occurences with your project name (`helloworld`).

Open the `angular.json` file. Replace all occurences with your project name (`helloworld`).
Also, in the serve.options.browserTarget attribute make sure to give the same value like the value of the id attribute in the manifest file. 
In our sample:

```JSON
"serve": {
          "builder": "@nrwl/angular:webpack-server",
          "options": {
            "browserTarget": "slb-samples-helloworld:build:dev",
          },

         "configurations": {
               "dev": {
                 "browserTarget": "slb-samples-helloworld:build:dev",
                 "servePath": "/ui/slb-samples-helloworld/"
               },
               ...
            },
}
```
Go to `.\web\apps\web-plugin\src\app\plugin.module.ts`, replace `protected dynamicComponents = [TodayComponent]` to `protected dynamicComponents = []`.

Go to `.\web\apps\web-plugin\src\app\feature-pages\` and delete the tasks folder.

Update your manifest file:

```JSON
{
    "schemaVersion": "2",
    "name": "HelloWorld",
    "id": "slb-samples-helloworld",
    "version": "{{version}}",
    "date": "{{date}}",
    "description": "A simple helloworld! plugin",
    "publisher": "SLB",
    "icon" : "data:image/png;base64,iVBORw0KGgoAAAANSUhEUg...",
    "implements" : [],
    "features": {
        "page:helloworld": {
            "description": "Enables access to \"Hello\" page",
            "name": "Hello Page",
            "targetApplication": "setup"
        },
    },
    "entryPoint" : "Slb.Planck.Helloworld.Plugin.exe",
    "deploymentTargets": [
        "drillops:23.11.0",
        "heisenberg:23.11.0"
    ],
    "ui": {
        "home": "/ui",
        "modules": [
            {
                "name": "slb-samples-helloworld",
                "target": "setup/helloworld",
                "entry": "helloworld/remoteEntry.mjs",
                "type": "feature",
                "parts": {
                    "hello": {
                        "path": "hello",
                        "name": "Say hello",
                        "icon": "quick-action",
                        "featureId": "page:helloworld",
                        "displayOrder": 1
                    }
                }
            }
        ]
    }
}
```

Try to follow a clean code structure like the one below:

```
lib
   ├── core
   ├── shared
   ├── hello
```

Where:

- core: contains core services and models
- shared contains shared code between pages/workflows
- hello: contains our module
- In web\apps\web-plugin\src\app\feature-pages\: create a folder named hello
- In web\apps\web-plugin\src\app\feature-pages\hello\ create hello.module.ts file
- In the hello.module.ts file paste the following code

```JS
import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { RouterModule } from "@angular/router";
import { SharedModule } from "../shared/shared.module";
import { CanActivateAuthGuard } from "@sdo/core";
@NgModule({
    imports:[
        CommonModule,
        SharedModule,
        RouterModule.forChild([])
    ],
    declarations: [],
    providers: [],
    exports: []
})
export class HelloModule{}
export {
};
```

In `web\apps\web-plugin\src\app\feature-pages\hello\` create a component named `hello`: `ng g c hello`

Open the `hello.component.html` file paste this following code:

```
<router-outlet></router-outlet>
```

Open the `hello.component.ts` file paste this following code:

```JS
import { ChangeDetectionStrategy, Component, Inject } from '@angular/core';
import { PLUGIN_DEPLOY_URL } from "@sdo/shell/api";
@Component({
  selector: 'sdo-hello',
  templateUrl: './hello.component.html',
  styleUrls: ['./hello.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class HelloComponent {
  constructor(@Inject(PLUGIN_DEPLOY_URL) public pluginDeployUrl: string) { }
}
```

Open the `hello.component.scss` file paste this following code:

```JS
@import '@sdo/web-components/theming';
.main {
  min-height: 100%;
  display: flex;
  flex-direction: column;
  align-items: stretch;
  flex-shrink: 0;
}
.content-panel {
  flex-grow: 1;

}
.label {
  font-size: 1.5rem;
  margin-left: 1.25rem;
}
```

In `web\apps\web-plugin\src\app\feature-pages\hello\` create a new component named `hello-page`: `ng g c hello-page`.

Open the `hello.module.ts` file and update it like this:

```JS
import { NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { RouterModule } from "@angular/router";
import { HelloComponent } from "./hello.component";
import { SharedModule } from "../shared/shared.module";
import { CanActivateAuthGuard } from "@sdo/core";
import { HelloPageComponent } from './hello-page/hello-page.component';
@NgModule({
    imports:[
        CommonModule,
        SharedModule,
        RouterModule.forChild([
            {
                path: "hello",
                component: HelloComponent,
                data: {
                    name: "Helloworld",
                    featureId: "page:helloworld"
                },
                children: [
                    {
                        path: "",
                        redirectTo: "helloworld",
                        pathMatch: "full"
                    },
                    {
                        path: "helloworld",
                        component: HelloPageComponent,
                    }
                ]
            }
        ])
    ],
    declarations: [
        HelloComponent,
        HelloPageComponent
    ],
    providers: [],
    exports: [HelloComponent]
})

export class HelloModule{}
export {
    HelloComponent,
    HelloPageComponent
};
```

Go to `web\apps\web-plugin\src\app\feature-pages\core\services`, create a new file named `helloworld.service.ts` and paste the following code:

```JS
import { HttpClient } from '@angular/common/http'
import { Injectable } from '@angular/core'
import { Observable } from 'rxjs'
import { Location } from '@angular/common';
@Injectable()
export class HelloworldService{
    private baseUrl='/api/helloworld';
    constructor(private httpClient: HttpClient){}

    sayHello():Observable<any>{
        return this.httpClient.get<any>(Location.joinWithSlash(this.baseUrl, 'message'));
    }
}
```

In `web\apps\web-plugin\src\app\feature-pages\core\services\` open the `service.module.ts` file and add `HelloworldService` in the providers array.

Open the hello-page.component.ts file and paste the following code:

```JS
import { Component, OnInit } from '@angular/core';
import { HelloworldService } from '../../core/services/helloworld.service';

@Component({
  selector: 'sdo-hello-page',
  templateUrl: './hello-page.component.html',
  styleUrls: ['./hello-page.component.scss']
})
export class HelloPageComponent implements OnInit {

  helloworld:any;
  constructor(private helloService: HelloworldService) { }

  ngOnInit(): void {
    this.getMessage()
  }

  getMessage():void{
    this.helloService.sayHello().subscribe((data)=>{
      this.helloworld = data;
    },
    (error)=>{
      
    })
  }
}
```
Open the hello-page.component.html file and paste the following code:

```
<h3>Message : {{helloworld.message}}</h3>
```

In web\apps\web-plugin\src\app\feature-pages open the feature-pages.module.ts file and import the HelloModule class like this:

```JS
import { CoreModule, HelloModule, ItemsModule} from "@sdo/feature-pages";
@NgModule({
  imports: [
    CoreModule,
    HelloModule,
  ],
})
export class FeaturePagesModule {}
```

## Proxy settings

Open the `web\proxy.conf.sdk.js` file and add the following code in the module.exports json object:

```JS
module.exports = {
  "/ui/slb-samples-helloworld/helloworld/*.*": {
        "target": "http://127.0.0.1:3333/",
        "secure": false
    },

"/api/slb-samples-helloworld": {
        "target": "http://localhost:12390/",
        "secure": false
 },
}
```

## Build & Run your new plugin

- Run your Helloworld-Plugin back-end on Visual Studio
- Run your Helloworld-Plugin front-end on VS code with this command: npm run start
- Open your browser on the localhost url: `http://localhost:7435/home/setup`

![Helloworld plugin](./attachments/helloworld-ui.png)

## Add another feature ("Item feature")

- In `web\apps\web-plugin\src\app\feature-pages\`, create a folder named `items`.
- In `web\apps\web-plugin\src\app\feature-pages\items`, create `items.module.ts` file.
- In the `items.module.ts` file paste the following code:

```JS
import { Component, NgModule } from "@angular/core";
import { CommonModule } from "@angular/common";
import { RouterModule } from "@angular/router";
import { SharedModule } from "../shared/shared.module";
import { CanActivateAuthGuard } from "@sdo/core";
import { ItemsComponent } from './items.component';
import { ListItemsComponent } from './items-page/list-items.component';

@NgModule({
    imports: [
        CommonModule,
        SharedModule,
        RouterModule.forChild([
            {
                path: "items",
                component:ItemsComponent,
                data: {
                    name: "Items",
                    featureId: "page:helloworld"
                },
                children:[
                    {
                        path: "",
                        redirectTo: "list",
                        pathMatch: "full"
                    },
                    {
                        path: "list",
                        component: ListItemsComponent,
                    }
                    
                ]
            }
        ])
    ],
    declarations: [
      ItemsComponent,
      ListItemsComponent
    ],
})

export class ItemsModule{}
export{
    ItemsComponent,
    ListItemsComponent
}
```

In `web\apps\web-plugin\src\app\feature-pages\items` create a component named `items`: `ng g c items`.

Open the `items.component.html` file paste this following code:

```
<router-outlet></router-outlet>
```

In `web\apps\web-plugin\src\app\feature-pages\items` create a new component named `list-items`: `ng g c list-items`.

Go to `web\apps\web-plugin\src\app\feature-pages\core\services`, create a new file named `item.service.ts` and paste the following code:

```JS
import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
@Injectable()
export class ItemService{

    private baseUrl='/api/helloworld/';

    constructor(private httpClient: HttpClient){}

    GetItems(): any
    {
        return this.httpClient.get<any[]>(this.baseUrl + "/items");
    }

    AddItem(item:any)
    {
        return this.httpClient.post<any[]>(this.baseUrl + "/items", item);
    }
}
```

In `web\apps\web-plugin\src\app\feature-pages\core\services\` open the `service.module.ts` file and add `ItemService` in the providers array.

Open the `list-items.component.ts` file and paste the following code:

```JS
import { Component, OnInit } from '@angular/core';
import { ItemService } from '../../core/services/item.service';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { data } from 'jquery';

@Component({
  selector: 'sdo-list-items',
  templateUrl: './list-items.component.html',
  styleUrls: ['./list-items.component.scss']
})
export class ListItemsComponent implements OnInit {
  Items: any[];
  ItemForm: FormGroup;
  constructor(private _itemService: ItemService, private fb: FormBuilder,) { }

  ngOnInit(): void {

    this.GetItems();

    this.ItemForm = this.fb.group({name: ['', Validators.required]});

  }

  GetItems(): void{
    this._itemService.GetItems().subscribe((data)=>{
      this.Items = data;
    },
    (error)=>{
      
    })
  }

  AddItem()
  {
    if(this.ItemForm.valid)
    {
      let item = {
        Name: this.ItemForm.value.name
      }

      this._itemService.AddItem(item).subscribe((data)=>{
        this.Items = data;
        this.ItemForm.reset();
      },
      (error)=>{
        
      })
    }
  }
}
```

Open the `list-items.component.html` file and paste the following code:

```HTML
<h3 class="title-item">list-items: </h3>
<ul *ngIf="Items !=null">
    <li *ngFor="let i of Items" class="txt-item">
        {{i.name}}
    </li>
</ul>
<div class="txt-fnt">
    <fieldset class="brdfiel">
        <legend>New Item</legend>
        <form [formGroup]="ItemForm" (ngSubmit)="AddItem()">
            <div class="flex-container">
                <div>
                    <label for="name">Name</label>
                </div>
                <div>
                    <input type="text" id="name" formControlName="name"/>
                </div>
                <div>
                    <button class="btn">New Item</button>
                </div>
            </div>
        </form>
    </fieldset>
</div>
```

Open the `list-items.component.scss` file and paste the following code:

```CSS
.title-item{
    color: #0000008A;
    font-size: 16px;
    font-family: 'Roboto';
    font-weight: bold;
}
.txt-item{
    color: #0000008A;
    font-size: 13px;
    font-family: 'Roboto';
}
.flex-container {
    display: flex;
    flex-wrap: nowrap;
}

.flex-container > div {
    margin: 10px;
    text-align: center;
}

.brdfiel{
    border: 2px, solid;
    border-color: #009FC2;
    font-size: large;
    padding-right: 0%;
}

.txt-fnt{
    color: #0000008A;
    font-size: 12px;
    font-family: "Roboto";
    max-width: 29px;
}
input{
    border: 1px solid #0000008A;
    border-bottom: 1px solid #009FC2;
    background-color: none;
    font-size: 12px;
    color: #009FC2;
    font-family: 'Roboto';
    height: 30px;
    max-width: 250px;
}
input:focus{
    background-color: none;
    border:  1px solid #009FC2;
    border-bottom: 2px solid #009FC2;
}
.btn{
    color: #ffff;
    font-size: 14px;
    font-weight: bold;
    font-family: 'Roboto';
    justify-content: baseline;
    border: none;
    background-color: #009FC2;
    padding: 3px;
    white-space: nowrap;
}
.btn:hover{
    color: #009FC2;
    background-color: #ffff;
    border: #009FC2 1px solid;
}
```

In `web\apps\web-plugin\src\app\feature-pages` open the `feature-pages.module.ts` file and import the `ItemsModule` class like this:

```JS
import { CoreModule, HelloModul, ItemsModule} from "@sdo/feature-pages";
@NgModule({
  imports: [
    CoreModule,
    HelloModule,
    ItemsModule
  ],
})
export class FeaturePagesModule {}
```

Return in back-end app and uggrade the `manifest` file:

```JSON
{
  	"schemaVersion": "2",
    "name": "HelloWorld",
    "id": "slb-samples-helloworld",
    "version": "{{version}}",
    "date": "{{date}}",
    "description": "A simple helloworld! plugin",
    "publisher": "SLB",
    "icon" : "data:image/png;base64,iVBORw0KGgoAAAANSUhEUg...",
    "implements" : [],
    "features": {
        "page:helloworld": {
            "description": "Enables access to \"Hello\" page",
            "name": "Hello Page",
            "targetApplication": "setup"
        },
    },
    "entryPoint" : "Slb.Planck.Helloworld.Plugin.exe",
    "deploymentTargets": [
        "drillops:23.11.0",
        "heisenberg:23.11.0"
    ],
    "ui": {
    "home": "/ui",
    "modules": [
      {
        "name": "slb-samples-helloworld",
        "target": "setup/helloworld",
        "entry": "helloworld/remoteEntry.mjs",
        "type": "feature",
        "parts": {
            "hello": {
                "path": "hello",
                "name": "Say hello",
                "icon": "quick-action",
                "featureId": "page:helloworld",
                "displayOrder": 1
            },
          "items": {
                "path": "items",
                "name": "Items",
                "icon": "hierachy",
                "featureId": "page:helloworld",
                "displayOrder": 2
            }
        }
      }
    ]
  }
}
```

Go to on the `HelloController.cs` file and add the news end-point:

```CS
namespace Slb.Planck.Helloworld.Controllers
{
    [ApiController]
    [Route("api/helloworld")]
    public class HelloworldController : ControllerBase
    {
	    private static List<Item> _listItems = new();
        public HelloworldController()
        {
        }

        [HttpGet("message")]
        public ActionResult<Response> GetMessage()
        {
            var response = new Response("Hello! World");
            return Ok(response);
        }

	    [HttpGet("items")]
        public ActionResult<List<Item>> GetItems()
        {
            return Ok(_listItems);
        }

        [HttpPost("items")]
        public ActionResult<List<Item>> AddItem(Item item)
        {
            _listItems.Add(item);
            return Ok(_listItems);
        }
    }

	public class Response
    {
        public string Message { get; set; }
        public Response(string message) => Message = message;   
    }

    public class Item
    {
        public string Name { get; set; }

        public Item(string name) => Name = name;
    }    
}

```

Run your `Helloworld-Plugin` back-end on Visual Studio

Run your `Helloworld-Plugin` front-end on VS code with this command: `npm run start`

Open your browser on the localhost url: `http://localhost:7435/home`

**Summary**: In this part we have created two new features ("Hello" feature and "Items" feature).

## Appendix

The tutorial above needs the manual creation of many files... The same result could be achieved by copying an existing set of files. 
It is faster, but does not provide the same learning experience.

- Create a new folder under `\\planck`, name it `ext-yourPluginName-plugin` (example ext-helloworld-plugin)
- Using gitbash create a new branch git on your master branch: `git checkout -b <yourNewBranch>` (example: `dev/username/YourPluginName-create-plugin`).
- Open the ext-todo-plugin folder, copy all its contents, and paste it under your folder newly created.
- Rename the Slb.Planck.Todo.Plugin.sln file to Slb.Planck.YourPluginName.Plugin.sln
- Double click on the file to Slb.Planck.YourPluginName.Plugin.sln file to open the project on Visual Studio (VS)
- RenameSlb.Planck.Todo.Plugin.csproj file to Slb.Planck.YourPluginName.Plugin.csproj
- Open the Slb.Planck.Todo.Plugin.csproj file, type on ctrl+f searches the Todo word and replace it by YourPluginName
- Always in your VS open the \misc\info.json file, chance the value of serviceName attribute to Slb.Planck.YourPluginName.Plugin
- Go to properties folder and chance the HttpPort value
- Open the manifest file and chance the following attributes values to the appropriate values
```
"name": "Slb.Planck.YourPluginName.Plugin"
"title": "YourPluginName"
"description": "Simple Task Management"
"tags": ["YourPluginName"]
"implements": { "YourControllerName": [ "http:?:/YourBaseUrl" ] }
"entryPoint": "EXE:Slb.Planck. YourPluginName.Plugin.exe",
```
- Open the `program.cs` file, remove all the code who you don’t need, rename the namespace to `Slb.Planck.YourPluginName`
- Go to controller folder and create your owner API controller.
- Now build and run!
