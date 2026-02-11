# Localization

Localization is the process of translating an application's resources into localized versions for each culture that the application will support. 

## Localization in .NET

We are following standard approach provided by .Net, please take a look at [official documentation](https://learn.microsoft.com/en-us/dotnet/core/extensions/localization) if needed. 

### Step by step guide

This sample can be found in [ToDo plugin](https://dev.azure.com/slb1-swt/Planck/_git/planck?version=GBmaster&path=/ext-todo-plugin) project.

1. Install `Slb.Planck.Extensions.Application.Library` package
2. Configure localization middleware 
    
    Add the following configuration to your start up files (`Program.cs` or `Startup.cs`).
   
```cs
builder.Services.ConfigureLocalization();
builder.Services.AddControllers(options =>
{
    options.Filters.Add<LocalizationFilter>();

});


var app = builder.Build();
app.UseLocalization();
```

That adds default configuration:

- SupportedCultures = new[] { "en-US", "es-ES", "zh-CN" },
- ResourcesPath = "Resources",
- ResourceBaseName = "SharedResource",
- ResourceAssemblyName = Entry Assembly Name,

If for some reason, the default configuration doesn't work - it can be overridden by supplying `LocalizationOptions` into `ConfigureLocalization(..)` and `UseLocalization(...)` methods

1. Add Resources
    
    In the `ResourceAssemblyName` assembly (your plugin assembly) create `ResourcesPath`  ("Resources") directory, add resource files for each supported culture with the filename in the format `{ResourceBaseName}.{culture}.resx` e.g. `SharedResource.es-ES.resx` or `SharedResource.zh-CN.resx` for default coonfiguration


     
4. Identify all fields that can be translated and mark them with `Localize` attribute.
   
```cs
public class MessagesResponse
{
    [Localize]
    public string Message { get; set; } = "No tasks are due today";
    
}
```

### Summary

Middleware intercepts responses, finds all properties with `Localize` attribute and tries to find translation in the resource files. If no (exact) match found it keeps value as is, no translation is made.
