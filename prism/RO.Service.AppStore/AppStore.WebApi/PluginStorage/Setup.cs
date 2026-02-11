using Slb.Prism.RO.Service.AppStore.WebAPI.BuilderExtensions;
using Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Artifactory;

namespace Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage
{
    public static class PluginStoreSetup
    {
        public static IServiceCollection AddPluginStoreServices(this IServiceCollection services, IConfiguration configuration)
        {
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));

            var environment = configuration.GetEnvironment();

            services.AddSingleton<IAccessTokenProvider, AccessTokenProvider>().Configure<AccessTokenProvider.Options>(
                opt =>
                {
                    opt.Endpoint = @"https://us2204aartd.jfrog.io/artifactory/";
                    opt.SecretName = $"{environment}-pluginstore-secret";
                });

            services.AddSingleton<IPluginStorage, ArtifactoryStorage>().Configure<ArtifactoryStorage.Options>(
                opt =>
                {
                    opt.Endpoint = @"https://us2204aartd.jfrog.io/artifactory/";
                    opt.UserName = "demoPluginStore";
                });

            return services;
        }
    }
}
