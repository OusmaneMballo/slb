using Slb.Prism.RO.Service.Fuse.WebApi.BuilderExtensions;
using Slb.Prism.Shared.Library.Discovery.Resolver;
using Slb.Prism.Shared.Library.MongoDB;

namespace Slb.Prism.RO.Service.Fuse.WebApi.DB
{
    public class DbConfig
    {
        public MongoConfig MongoConfig { get; set; }
    }

    public class MongoConfig
    {
        public string DatabaseId { get; set; }
    }

    public static class DbSetup
    {
        public static IServiceCollection AddDbServices(this IServiceCollection services, IConfiguration configuration, IEntitiesConfiguration entitiesConfiguration)
        {
            _ = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _ = entitiesConfiguration ?? throw new ArgumentNullException(nameof(entitiesConfiguration));

            InitializeMongo(services, configuration);
            var entitiesSetup = new EntitiesSetup(services);
            entitiesSetup.Setup();
            entitiesConfiguration.Setup(entitiesSetup);

            return services;
        }

        private static void InitializeMongo(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton(serviceProvider =>
            {
                var environment = configuration.GetEnvironment();
                var config = configuration.GetSection("Database").Get<DbConfig>();
                var secretResolver = serviceProvider.GetRequiredService<ISecretResolver>();
                DatabaseConfig databaseConfig = new()
                {
                    ConnectionString = secretResolver.GetSecretAsync($"{environment}-Mongo-{config.MongoConfig.DatabaseId}-ReadWrite-ConnectionString").GetAwaiter().GetResult(),
                    Database = secretResolver.GetSecretAsync($"{environment}-Mongo-{config.MongoConfig.DatabaseId}-ReadWrite-DatabaseName").GetAwaiter().GetResult()
                };

                var databaseClient = new DatabaseClientBuilder()
                    .AddLogger(serviceProvider.GetRequiredService<ILogger<IDatabaseClient>>())
                    .Build(databaseConfig);

                return databaseClient;
            });
        }
    }
}
