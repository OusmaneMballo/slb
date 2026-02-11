using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;

using Slb.Planck.Apis.Businesses.Client;
using Slb.Planck.Apis.ChannelCatalog.Client;
using Slb.Planck.Apis.Quantities.Client;
using Slb.Planck.Apis.Settings.Client;
using Slb.Planck.Apis.TimeData.Client;

using Slb.Planck.Core.Application.Hosting.Filters;
using Slb.Planck.Core.UnitConverter;

using Slb.Planck.Extensions.Application.Hosting;
using Slb.Planck.Extensions.Application.Hosting.Http;

using Slb.Planck.HealthMonitoring;

using Modbus.Repository.DataBase;
using Modbus.Repository.Domains;
using Modbus.Repository.Repositories;
using Modbus.Repository.Services;

using Slb.Planck.Modbus;
using Slb.Planck.Modbus.Logic;
using Slb.Planck.Modbus.Logic.Configuration.Config;
using Slb.Planck.Modbus.BackgroundServices;
using Slb.Planck.Modbus.Repository.Repositories;

var builder = PlanckApplication.CreateBuilder(args)
    .Setup(new GeneralInfo
    {
        // used by logger in proc, in IOutboundHeaderProvider as the caller
        Name = "Modbus"
    }, new ServerInfo
    {
        MvcFilters = new Type[]
        {
            typeof(ModelLoggingFilter),
            typeof(UnitConversionFilter) // enables unit conversion for http requests
		},
        StaticFileOptions = new StaticFileOptions { RequestPath = "/ui", FileProvider = new PhysicalFileProvider(Path.Combine(typeof(Slb.Planck.Modbus.Program).Location(), "ui")) },
        SwaggerOptions = new SwaggerOptions
        {
            XmlCommentsFilePath = Path.Combine(AppContext.BaseDirectory, $"{typeof(Slb.Planck.Modbus.Program).Assembly.GetName().Name}.xml")
        }
    }, new MessagingInfo
    {
        InterfaceTypes = Array.Empty<Type>()
    });

builder.Services.AddUnitConversion(new UnitConversionFilter.Options { Clone = o => JsonConvert.DeserializeObject(JsonConvert.SerializeObject(o), o.GetType()) });
builder.Services.AddCors(options => options.AddDefaultPolicy(
    b =>
    {
        b.AllowAnyHeader()
         .AllowAnyMethod()
         .AllowCredentials()
         .SetIsOriginAllowed((host) => true);
    }));

builder.Services.AddSignalR();

builder.Services.AddConfig(builder.Configuration);

builder.Services.AddHealthStatus();

builder.Services.AddPlanckHttpClient<IBusinessesClient, BusinessesClient>("businesses");
builder.Services.AddPlanckHttpClient<IChannelCatalogRpcClient, ChannelCatalogRpcClient>("quantities");
builder.Services.AddPlanckHttpClient<IQuantitiesRpcClient, QuantitiesRpcClient>("quantities");
builder.Services.AddPlanckHttpClient<ISettingsClient, SettingsClient>("quantities");
builder.Services.AddPlanckHttpClient<ITimeDataClient, TimeDataClient>("timedata");

builder.Services.AddOptions<ModbusOptions>().Bind(builder.Configuration.GetSection(ModbusOptions.Name));
builder.Services.AddOptions<LogOptions>().Bind(builder.Configuration.GetSection(LogOptions.Name));

builder.Services.AddDbContext<DatabaseContext>(x => x.UseSqlite($"Data Source={SqLiteDataBase.GetFilePath(builder.Configuration)}"));
builder.Services.AddSingleton<IDeviceRepository, DeviceRepository>();
builder.Services.AddSingleton<IDeviceConfigurationRepository, DeviceConfigurationRepository>();
builder.Services.AddSingleton<IDeviceRepositoryService, DeviceRepositoryService>();
builder.Services.AddSingleton<IDeviceConfigurationService, DeviceConfigurationService>();

builder.Services.AddLocalServices();
builder.Services.AddHostedService<ServiceConnectionInitializer>();

var app = builder.Build();
app.UseCors();

app.SetupMiddleware()
    .AddSystemEndpoints()
    .Migrate()
    .Go();

// make visible for tests
namespace Slb.Planck.Modbus
{
    public partial class Program { }
}
