using Slb.Prism.Shared.Library.MongoDB;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using MongoDB.Driver;

namespace Slb.Prism.RO.Service.Fuse.WebApi.DB;


public interface IDbEntity : IDocument
{
    string Type { get; set; }
}

public class DbEntityBase : IDbEntity
{
    [Required]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [JsonIgnore]
    public long? LastUpdateTicks { get; set; }

    [JsonIgnore]
    public string Type { get; set; }
}

public class DbEntityConfiguration<T> where T : IDbEntity
{
    public MongoEntityConfiguration<T> MongoConfiguration { get; }

    public bool TenantBased { get; set; }

    public DbEntityConfiguration(MongoEntityConfiguration<T> mongoConfiguration, bool tenantBased)
    {
        MongoConfiguration = mongoConfiguration;
        TenantBased = tenantBased;
    }
}

public class MongoEntityConfiguration<T> where T : IDbEntity
{
    public string CollectionName { get; init; }
    public string EntityType { get; init; }

    private readonly Func<IDatabaseClient, string, string, IMongoCollection<T>> _createMongoCollection;

    public MongoEntityConfiguration(string collectionName, string entityType, Func<IDatabaseClient, string, string, IMongoCollection<T>> createMongoCollection)
    {
        CollectionName = collectionName;
        EntityType = entityType;
        _createMongoCollection = createMongoCollection;
    }

    public IMongoCollection<T> GetCollection(IDatabaseClient databaseClient, string dataPartitionId)
    {
        return _createMongoCollection(databaseClient, CollectionName, dataPartitionId);
    }
}
