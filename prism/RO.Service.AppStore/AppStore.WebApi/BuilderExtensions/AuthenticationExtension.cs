using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Protocols;
using Slb.Prism.Shared.Library.CircuitBreaker.WebAPI;
using Slb.Prism.Shared.Library.Discovery;
using Slb.Prism.Shared.Library.Logging.Http;
using Slb.Prism.Shared.Library.Security.Token;

namespace Slb.Prism.RO.Service.AppStore.WebAPI.BuilderExtensions;

internal static class AuthenticationExtension
{
    private const string SauthKey = "sauth";

    // Consul configuration name
    private const string SauthServiceUri = "SAuth-V2-Token-Service-Url";
    private const string SauthUri = "SAuth-V2-Url";

    public static void ConfigurePrismAuthentication(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(options =>
        {
            options.DefaultForbidScheme = SauthKey;
        }).AddJwtBearer(SauthKey, options =>
        {
            options.TokenValidationParameters.ValidateAudience = false;
            options.TokenValidationParameters.ValidateIssuer = false;
            options.TokenValidationParameters.SaveSigninToken = true;
            // options.TokenValidationParameters.ValidAudience = "";

            var serviceProvider = builder.Services.BuildServiceProvider();
            var sauthSchema = serviceProvider.GetConfigurationValueAsync<string>(SauthUri)
                .GetAwaiter().GetResult();
            options.MetadataAddress = $"{sauthSchema}.well-known/openid-configuration";
        });

        builder.Services.PostConfigureAll<JwtBearerOptions>(c =>
        {
            if (c.ConfigurationManager is ConfigurationManager<OpenIdConnectConfiguration> configurationManager)
            {
                configurationManager.AutomaticRefreshInterval = new TimeSpan(0, 30, 0);
                configurationManager.RefreshInterval = new TimeSpan(0, 0, 20);
            }
        });

        builder.Services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddAuthenticationSchemes(SauthKey)
                .Build();

            options.AddPolicy(SauthKey, policy =>
            {
                policy.AuthenticationSchemes.Add(SauthKey);
                policy.RequireAuthenticatedUser();
            });
        });

        builder.Services.ConfigureHttpClient(SAuthService.ClientName, (provider, client) =>
            {
                var sAuthTokenUri = provider.GetConfigurationValueAsync<string>(SauthServiceUri)
                    .GetAwaiter().GetResult();
                client.BaseAddress = new Uri(sAuthTokenUri);
            }, breakSeconds: 120)
            .AddPrismLoggingHandler();
        builder.Services.AddPrismTokenService();
    }
}