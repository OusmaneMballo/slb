using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Slb.Planck.Acquisition.OpcUa;
using Slb.Planck.Core.Application.Hosting.Filters;
using Slb.Planck.Core.Logging.Extensions;
using Slb.Planck.Extensions.Application.Hosting;
using Slb.Planck.HealthMonitoring;

var builder = PlanckApplication.CreateBuilder(args);
builder.Logging.AddMicrosoftILoggerAdapter();

builder.Setup(
    new GeneralInfo
    {
        Name = "OpcUa"
    },
    new ServerInfo
    {
        MvcFilters = new[]
        {
            typeof(ModelLoggingFilter)
        },
        StaticFileOptions = new StaticFileOptions { RequestPath = "/ui", FileProvider = new PhysicalFileProvider(Path.Combine(typeof(Program).Location(), "ui")) },
        SwaggerOptions = new SwaggerOptions
        {
            XmlCommentsFilePath = Path.Combine(AppContext.BaseDirectory, $"{typeof(Program).Assembly.GetName().Name}.xml")
        }
    }
);

var services = builder.Services;

services.AddCors(options => options.AddDefaultPolicy(
    b =>
    {
        b.AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .SetIsOriginAllowed((host) => true);
    }));
services.AddSignalR();
services.AddHealthStatus();
services.AddOpcUaPluginServices();

var app = builder.Build();
app.UseCors();
app.SetupMiddleware()
    .AddSystemEndpoints()
    .Go();

namespace Slb.Planck.Acquisition.OpcUa
{
    public partial class Program { }
}