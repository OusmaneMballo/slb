using MongoDB.Driver;

using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.DB;

public interface IEntitiesConfiguration
{
    void Setup(IEntitiesSetup entitiesSetup);
}

public class EntitiesConfiguration : IEntitiesConfiguration
{
    public void Setup(IEntitiesSetup entitiesSetup)
    {
        // Fuse Entities
        entitiesSetup.AddEntity(CreateConfiguration(new MongoEntityConfiguration<UserInfo>(
            "UserInfos", "UserInfo",
            (databaseClient, collectionName, dataPartitionId) =>
            {
                var collection = databaseClient.GetCollection<UserInfo>(collectionName, dataPartitionId);

                var userIdIndex = new CreateIndexModel<UserInfo>(Builders<UserInfo>.IndexKeys.Ascending(user => user.Id));
                collection.Indexes.CreateOne(userIdIndex);

                var userEmailIndex = new CreateIndexModel<UserInfo>(Builders<UserInfo>.IndexKeys.Ascending(user => user.Email));
                collection.Indexes.CreateOne(userEmailIndex);

                return collection;
            }), false));

        entitiesSetup.AddEntity(CreateConfiguration(new MongoEntityConfiguration<UserPreference>(
            "UserPreferences", "UserPreference",
            (databaseClient, collectionName, dataPartitionId) =>
            {
                var collection = databaseClient.GetCollection<UserPreference>(collectionName, dataPartitionId);

                return collection;
            }), false));

        entitiesSetup.AddEntity(CreateConfiguration(new MongoEntityConfiguration<Plugin>(
            "Plugins", "Plugin",
            (databaseClient, collectionName, dataPartitionId) =>
            {
                var collection = databaseClient.GetCollection<Plugin>(collectionName, dataPartitionId);

                var pluginIdIndex = new CreateIndexModel<Plugin>(Builders<Plugin>.IndexKeys.Ascending(plugin => plugin.PluginId));
                collection.Indexes.CreateOne(pluginIdIndex);

                return collection;
            }), false));

        entitiesSetup.AddEntity(CreateConfiguration(new MongoEntityConfiguration<Build>(
            "Builds", "Build",
            (databaseClient, collectionName, dataPartitionId) =>
            {
                var collection = databaseClient.GetCollection<Build>(collectionName, dataPartitionId);

                var pluginIdIndex = new CreateIndexModel<Build>(Builders<Build>.IndexKeys.Descending(b => b.PluginId));
                collection.Indexes.CreateOne(pluginIdIndex);

                var buildVersionIndex = new CreateIndexModel<Build>(Builders<Build>.IndexKeys.Descending(b => b.Version));
                collection.Indexes.CreateOne(buildVersionIndex);
                
                return collection;
            }), false));

        entitiesSetup.AddEntity(CreateConfiguration(new MongoEntityConfiguration<Attachment>(
            "Attachments", "Attachment",
            (databaseClient, collectionName, dataPartitionId) =>
            {
                var collection = databaseClient.GetCollection<Attachment>(collectionName, dataPartitionId);
                var buildIdIndex = new CreateIndexModel<Attachment>(Builders<Attachment>.IndexKeys.Ascending(build => build.ParentId));
                collection.Indexes.CreateOne(buildIdIndex);

                return collection;
            }), false));

        entitiesSetup.AddEntity(CreateConfiguration(new MongoEntityConfiguration<AuditLogEntry>(
            "AuditLogs", "AuditLog",
            (databaseClient, collectionName, dataPartitionId) =>
            {
                var collection = databaseClient.GetCollection<AuditLogEntry>(collectionName, dataPartitionId);
                var buildIdIndex = new CreateIndexModel<AuditLogEntry>(Builders<AuditLogEntry>.IndexKeys.Ascending(build => build.EntityId));
                collection.Indexes.CreateOne(buildIdIndex);

                return collection;
            }), false));
    }

    private static DbEntityConfiguration<T> CreateConfiguration<T>(MongoEntityConfiguration<T> mongoEntityConfig, bool tenantBased) where T : IDbEntity
    {
        return new DbEntityConfiguration<T>(mongoEntityConfig, tenantBased);
    }
}
