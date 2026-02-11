using System.Text.RegularExpressions;

using Microsoft.Net.Http.Headers;

using SendGrid.Extensions.DependencyInjection;

using Slb.Planck.Apis.AppStore.Client;
using Slb.Prism.RO.Service.Fuse.WebApi;
using Slb.Prism.RO.Service.Fuse.WebApi.BuilderExtensions;
using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.FileStorage;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;

using Slb.Prism.Shared.Library.Logging.StackTrace;

WebApplication app = null;

var builder = WebApplication.CreateBuilder(args);

AggregatableException.CallStackPicker.Add(new Regex(@"^Slb\.Prism\..*", RegexOptions.Compiled));

builder.ConfigureAspNetCore();
builder.ConfigureSwaggerOptions();
builder.ConfigurePrismLogging();
builder.ConfigurePrismConsulAndKeyVault();
builder.ConfigurePrismAuthentication(() => app!.Services);

RegisterServices(builder);

app = builder.Build();

app.UseSwaggerOptions();
app.UsePrismLogging();
app.UseAspNetCore();

//todo: enable once user management is done
app.UseAuthentication().UseAuthorization();

app.Run();

void RegisterServices(WebApplicationBuilder b)
{
    var services = b.Services;
    services.Configure<PlatformReleases>(b.Configuration.GetSection("PlatformReleases"));

    services.AddDbServices(b.Configuration, new EntitiesConfiguration());
    services.AddMemoryCache(); // used by database services
    services.AddAutoMapper(typeof(Program));
    services.AddHttpContextAccessor();
    services.AddHttpClient<IAppStoreRpcClient, AppStoreRpcClient>((provider, client) =>
    {
        var configHelper = provider.GetRequiredService<IConfigResolver>();
        client.BaseAddress = new Uri(configHelper.AppStoreUrl);

        var context = provider.GetService<IHttpContextAccessor>().HttpContext;
        string auth = context?.Request.Headers.Authorization; //need to replace with service account credentials
        if (!string.IsNullOrEmpty(auth))
        {
            client.DefaultRequestHeaders.Add(HeaderNames.Authorization, auth);
        }
    });
    services.AddSendGrid((provider, options) =>
    {
        options.ApiKey = provider.GetRequiredService<IConfigResolver>().SendGridApiKey.ToUnsecuredString();
    });

    services.AddSingleton<IUserService, UserService>();
    services.AddSingleton<IConfigResolver, ConfigResolver>();
    services.AddSingleton<IAzureBlobStorage, AzureBlobStorage>();
    services.AddSingleton<IApprovalService, ApprovalService>();
    services.AddSingleton<INotificationService, NotificationService>();
    services.AddSingleton<ITemplateRepository, TemplateRepository>();

    services.AddScoped<IAuditLogService, AuditLogService>();
    services.AddScoped<IFileStorageService, FileStorageService>();
    services.AddScoped<IPluginService, PluginService>();
    services.AddScoped<IBuildService, BuildService>();
    services.AddScoped<IUserInfoService, UserInfoService>();
    services.AddScoped<IAppStoreService, AppStoreService>();
    services.AddScoped<IReleaseService, ReleaseService>();
    services.AddScoped<IPluginPackBuildService, PluginPackBuildService>();
    services.AddScoped<ISearchService, SearchService>();
}

namespace Slb.Prism.RO.Service.Fuse.WebApi
{
    // make visible for tests
    public sealed partial class Program { }
}