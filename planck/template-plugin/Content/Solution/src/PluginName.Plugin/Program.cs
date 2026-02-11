using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
#if (includeFE)
using Microsoft.Extensions.FileProviders;
#endif
#if (includeDB)
using Microsoft.EntityFrameworkCore;
#endif

using Newtonsoft.Json;
using Slb.Planck.Apis.Quantities.Client;
using Slb.Planck.Apis.Settings.Client;
using Slb.Planck.Core.Application.Hosting.Filters;
using Slb.Planck.Core.UnitConverter;
using Slb.Planck.Extensions.Application.Hosting;
using Slb.Planck.Extensions.Application.Hosting.Http;
using Slb.Planck.HealthMonitoring;
using Slb.Planck.PluginName.Services;
#if (includeDB)
using Slb.Planck.PluginName;
using PluginName.Repository.Data;
using PluginName.Repository.Domains;
using PluginName.Repository.Repositories;
#endif

var builder = PlanckApplication.CreateBuilder(args)
    .Setup(
        new GeneralInfo
        {
            Name = "pluginname"
        },
        new ServerInfo
        {
            MvcFilters = new Type[]
            {
                typeof(ModelLoggingFilter),
                typeof(UnitConversionFilter)
            },
#if (includeFE)
			StaticFileOptions = new StaticFileOptions { RequestPath = "/ui", FileProvider = new PhysicalFileProvider(Path.Combine(typeof(Program).Location(), "ui")) },
#endif
            SwaggerOptions = new SwaggerOptions
            {
                XmlCommentsFilePath = Path.Combine(AppContext.BaseDirectory, $"{typeof(Slb.Planck.PluginName.Program).Assembly.GetName().Name}.xml")
            }
        },
        new MessagingInfo
        {
            InterfaceTypes = Array.Empty<Type>()
        }
    );

builder.Services.AddUnitConversion(new UnitConversionFilter.Options { Clone = o => JsonConvert.DeserializeObject(JsonConvert.SerializeObject(o), o.GetType()) });
builder.Services.AddCors(options => options.AddDefaultPolicy(
    b =>
    {
        b.AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials()
        .SetIsOriginAllowed((host) => true);
    }));
builder.Services.AddHealthStatus();
builder.Services.AddPlanckHttpClient<IQuantitiesRpcClient, QuantitiesRpcClient>("quantities");
builder.Services.AddPlanckHttpClient<ISettingsClient, SettingsClient>("quantities");
builder.Services.AddTransient<IMessageService, MessageService>();

#if (includeDB)
	builder.Services.AddDbContext<DatabaseContext>(x => x.UseSqlite($"Data Source={SqLiteDataBase.GetFilePath(builder.Configuration)}"));
	builder.Services.AddScoped<IRepository<Item>, ItemRepository>();
	builder.Services.AddTransient<IItemService, ItemService>();
#endif

var app = builder.Build();
app.UseCors();
app.SetupMiddleware()
    .AddSystemEndpoints()
#if (includeDB)
	.Migrate()
#endif
    .Go();

namespace Slb.Planck.PluginName
{
    public partial class Program { }
}