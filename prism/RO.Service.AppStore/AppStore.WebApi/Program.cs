using System.Text.RegularExpressions;
using Slb.Prism.RO.Service.AppStore.WebAPI.BuilderExtensions;
using Slb.Prism.Shared.Library.Logging.StackTrace;
using Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage;

var builder = WebApplication.CreateBuilder(args);

AggregatableException.CallStackPicker.Add(new Regex(@"^Slb\.Prism\..*", RegexOptions.Compiled));

builder.ConfigureAspNetCore();
builder.ConfigureSwaggerOptions();
builder.ConfigurePrismLogging();
builder.ConfigurePrismConsulAndKeyVault();
builder.ConfigurePrismAuthentication();
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxResponseBufferSize = null;
});

RegisterServices(builder);

var app = builder.Build();

app.UseSwaggerOptions();
app.UsePrismLogging();
app.UseAspNetCore();

app.Run();

void RegisterServices(WebApplicationBuilder b)
{
    var services = b.Services;

    services.AddAutoMapper(typeof(Program));
    
    services.AddPluginStoreServices(b.Configuration);
}
