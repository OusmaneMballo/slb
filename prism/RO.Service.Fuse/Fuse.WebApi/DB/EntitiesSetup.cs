using Microsoft.Extensions.Caching.Memory;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Bson.Serialization;
using MongoDB.Bson;
using MongoDB.Driver;
using Slb.Prism.Shared.Library.MongoDB;

namespace Slb.Prism.RO.Service.Fuse.WebApi.DB;

public interface IEntitiesSetup
{
    void AddEntity<T>(DbEntityConfiguration<T> configuration) where T : IDbEntity;
}

public class EntitiesSetup : IEntitiesSetup
{
    private readonly HashSet<string> _seenEntityTypes = new();
    private readonly HashSet<string> _seenEntityTypeFields = new();

    private readonly IServiceCollection _services;
    private readonly MemoryCacheEntryOptions _collectionsCacheEntryOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromHours(1));

    public EntitiesSetup(IServiceCollection services)
    {
        _services = services;
    }

    public void Setup()
    {
        var conventionPack = new ConventionPack
            {
                new CamelCaseElementNameConvention()
            };

        ConventionRegistry.Register(nameof(CamelCaseElementNameConvention), conventionPack, _ => true);

        BsonSerializer.RegisterIdGenerator(
            typeof(string),
            StringObjectIdGenerator.Instance
        );

        BsonSerializer.RegisterSerializer(new DecimalSerializer(BsonType.Decimal128));

        BsonClassMap.RegisterClassMap<DbEntityBase>(cm =>
        {
            cm.AutoMap();
            cm.IdMemberMap.SetSerializer(new StringSerializer(BsonType.String));
        });
    }

    public void AddEntity<T>(DbEntityConfiguration<T> configuration) where T : IDbEntity
    {
        _ = configuration ?? throw new ArgumentNullException(nameof(configuration));

        var mongoConfiguration = configuration.MongoConfiguration;
        var entityType = mongoConfiguration.EntityType;

        _services.AddScoped<IMongoRepository<T>>(serviceProvider =>
        {
            var databaseClient = serviceProvider.GetRequiredService<IDatabaseClient>();

            string dataPartitionId = null;
            if (configuration.TenantBased)
            {
                var httpContextAccessor = serviceProvider.GetRequiredService<IHttpContextAccessor>();
                dataPartitionId = httpContextAccessor.HttpContext?.Request.Headers["slb-data-partition-id"];

                if (string.IsNullOrEmpty(dataPartitionId))
                {
                    throw new ArgumentException("No data partition ID set");
                }
            }

            var collectionsCache = serviceProvider.GetRequiredService<IMemoryCache>();
            var collectionCacheKey = GetCollectionCacheKey(entityType, dataPartitionId);

            if (!collectionsCache.TryGetValue(collectionCacheKey, out IMongoCollection<T> collection))
            {
                collection = mongoConfiguration.GetCollection(databaseClient, dataPartitionId);
                collectionsCache.Set(collectionCacheKey, collection, _collectionsCacheEntryOptions);
            }

            return new MongoRepository<T>(collection, mongoConfiguration);
        });

        _services.AddScoped<IRepository<T>>(serviceProvider => serviceProvider.GetRequiredService<IMongoRepository<T>>());

        _services.AddScoped<ICrossTenantRepository<T>>(serviceProvider =>
        {
            var databaseClient = serviceProvider.GetRequiredService<IDatabaseClient>();
            return new MongoCrossTenantRepository<T>(databaseClient, mongoConfiguration);
        });


        if (IsDuplicateEntityType(configuration) || IsDuplicateEntityTypeField(entityType))
        {
            throw new InvalidOperationException($"Duplicate entity type found: {entityType} - {configuration}");
        }
    }

    private static string GetCollectionCacheKey(string entityType, string dataPartitionId)
    {
        return $"{nameof(EntitiesSetup)}_{entityType}_{dataPartitionId}";
    }

    private bool IsDuplicateEntityType<T>(T type)
    {
        return !_seenEntityTypes.Add(type.GetType().FullName);
    }

    private bool IsDuplicateEntityTypeField(string entityType)
    {
        return !_seenEntityTypeFields.Add(entityType);
    }
}

