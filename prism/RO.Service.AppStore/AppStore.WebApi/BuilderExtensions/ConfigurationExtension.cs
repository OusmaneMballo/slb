using System.Diagnostics;
using Slb.Prism.Shared.Library.CircuitBreaker.WebAPI;
using Slb.Prism.Shared.Library.Discovery;
using Slb.Prism.Shared.Library.Discovery.Resolver;
using Slb.Prism.Shared.Library.Logging.Http;

namespace Slb.Prism.RO.Service.AppStore.WebAPI.BuilderExtensions;

internal static class ConfigurationExtension
{
    private const string EnvironmentName = "env";
    private const string ConsulName = "consulUri";

    public static void ConfigurePrismConsulAndKeyVault(this WebApplicationBuilder builder)
    {
        var environment = Environment.GetEnvironmentVariable(EnvironmentName);  // "intro";
        var consulUri = Environment.GetEnvironmentVariable(ConsulName); // "https://13.91.47.250/";
        Debug.Assert(consulUri != null && environment != null, nameof(environment) + " != null and " + nameof(consulUri) + " != null");

        builder.Services
            .ConfigureHttpClient(ConfigurationResolver.ClientName, new Uri(consulUri), true)
            .AddPrismLoggingHandler();
        builder.Services
            .ConfigureHttpClient(SecretResolver.ClientName)
            .AddPrismLoggingHandler();
        builder.Services.AddPrismDiscoveryService(environment, CredentialProviderType.Secret);
    }

    public static string GetEnvironment(this IConfiguration configuration)
    {
        return configuration.GetValue<string>("env");
    }
}