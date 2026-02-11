using Slb.Prism.Shared.Library.Logging.AKS.Extensions;
using Slb.Prism.Shared.Library.Logging.AKS.IOC;
using Slb.Prism.Shared.Library.Logging.AspNetCore;
using Slb.Prism.Shared.Library.Logging.AspNetCore.Attributes;
using Slb.Prism.Shared.Library.Logging.Http;

namespace Slb.Prism.RO.Service.AppStore.WebAPI.BuilderExtensions;

internal static class LoggingExtension
{
    // environment variable names
    private const string EnvironmentName = "env";

    public static void ConfigurePrismLogging(this WebApplicationBuilder builder)
    {
        LogContextExtension.SetupLogContext(Environment.GetEnvironmentVariable(EnvironmentName));
        builder.Logging.ClearProviders();
        builder.Services.AddPrismLoggingService(builder.Configuration);
        builder.Services.AddScoped<AuditLoggingAttribute>();
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddPrismLoggingHandlerService(option =>
        {
            option.ReadResponseBodyIntoMemory = false;
        });
    }

    public static void UsePrismLogging(this WebApplication app)
    {
        app.UsePrismWebApiLogging(options =>
        {
            options.DumpRequestBody = false;
            options.DumpWhenException = true;
            options.RequestBeginLogging = false;
            options.RequestEndLogging = true;
        });
        app.UsePrismExceptionLogging();
    }
}