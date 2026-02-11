using System.Security.Claims;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.JsonWebTokens;

using Slb.Prism.RO.Service.Fuse.WebApi.UserManagement;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.Shared.Library.CircuitBreaker.WebAPI;
using Slb.Prism.Shared.Library.Discovery;
using Slb.Prism.Shared.Library.Logging.Http;
using Slb.Prism.Shared.Library.Security.Token;

namespace Slb.Prism.RO.Service.Fuse.WebApi.BuilderExtensions;

internal static class AuthenticationExtension
{
    public static void ConfigurePrismAuthentication(this WebApplicationBuilder builder, Func<IServiceProvider> serviceProviderFunc)
    {
        var configuration = builder.Configuration;
        string sauthKey = configuration.GetSection("ServiceAuthentication").GetSection("SauthKey").Value;
        string sauthServiceUri = configuration.GetSection("ServiceAuthentication").GetSection("SauthServiceUri").Value;
        string sauthUri = configuration.GetSection("ServiceAuthentication").GetSection("SauthUri").Value;
        builder.Services
            .AddSingleton<IUserInfoProvider, UserInfoProvider>()
            .Configure<UserInfoProvider.Options>(opt =>
            {
                opt.SauthUri = sauthServiceUri;
                opt.DelfiCommunicator = configuration.GetSection("DelfiCommunicator").GetSection("UriKey").Value;
            });

        builder.Services
            .AddAuthentication(options =>
            {
                options.DefaultForbidScheme = sauthKey;
                options.DefaultAuthenticateScheme = configuration.GetSection("ServiceAuthentication").GetSection("SauthKey").Value;
            })
            .AddJwtBearer(sauthKey, options =>
            {
                options.TokenValidationParameters.ValidateAudience = false;
                options.TokenValidationParameters.ValidateIssuer = false;
                options.TokenValidationParameters.SaveSigninToken = true;
                var serviceProvider = serviceProviderFunc();

                var sauthSchema = serviceProvider.GetConfigurationValueAsync<string>(sauthUri).GetAwaiter().GetResult();
                options.MetadataAddress = $"{sauthSchema}.well-known/openid-configuration";
            });

        builder.Services.PostConfigureAll<JwtBearerOptions>(configOptions =>
        {
            if (configOptions.ConfigurationManager is ConfigurationManager<OpenIdConnectConfiguration> configurationManager)
            {
                configurationManager.AutomaticRefreshInterval = new TimeSpan(0, 30, 0);
                configurationManager.RefreshInterval = new TimeSpan(0, 0, 20);
            }

            configOptions.Events = new JwtBearerEvents()
            {
                OnTokenValidated = ctx =>
                {
                    var principal = ctx.Principal;
                    if (principal != null && principal.Identity.IsAuthenticated)
                        return AppendUserInfo(ctx);
                    return Task.CompletedTask;
                }
            };
        });

        builder.Services.AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddAuthenticationSchemes(sauthKey)
                .Build();

            options.AddPolicy(sauthKey, policy =>
            {
                policy.AuthenticationSchemes.Add(sauthKey);
                policy.RequireAuthenticatedUser();
            });
        });

        builder.Services.ConfigureHttpClient(SAuthService.ClientName, (provider, client) =>
            {
                var sAuthTokenUri = provider.GetConfigurationValueAsync<string>(sauthServiceUri)
                    .GetAwaiter().GetResult();
                client.BaseAddress = new Uri(sAuthTokenUri);
            }, breakSeconds: 120)
            .AddPrismLoggingHandler();
        builder.Services.AddPrismTokenService();
    }

    private static async Task AppendUserInfo(TokenValidatedContext ctx)
    {
        try
        {
            var userInfoProvider = ctx.HttpContext.RequestServices.GetRequiredService<IUserInfoProvider>();
            UserInfo userInfo = await userInfoProvider.GetUserInfo((JsonWebToken)ctx.SecurityToken);

            var claims = new List<Claim>()
            {
                new (ClaimTypes.NameIdentifier, userInfo.Email),
                new (ClaimTypes.Email, userInfo.Email),
                new (ClaimTypes.Name, userInfo.DisplayName),
            };

            if (!string.IsNullOrEmpty(userInfo.GivenName))
                claims.Add(new Claim(ClaimTypes.GivenName, userInfo.GivenName));

            if (!string.IsNullOrEmpty(userInfo.Surname))
                claims.Add(new Claim(ClaimTypes.Surname, userInfo.Surname));

            if (userInfo.Roles?.Length > 0)
                claims.AddRange(userInfo.Roles.Select(r => new Claim(ClaimTypes.Role, r)));

            ctx.Principal.AddIdentity(new ClaimsIdentity(claims));
        }
        catch (Exception ex)
        {
            ctx.Fail(ex);
        }
    }
}