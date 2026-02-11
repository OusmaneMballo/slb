using Slb.Prism.Shared.Library.MongoDB;
using System.Linq.Expressions;

namespace Slb.Prism.RO.Service.Fuse.WebApi.DB;

public interface ICrossTenantRepository<T> where T : IDbEntity
{
    Task<IList<T>> Query(IList<string> tenantIds, Expression<Func<T, bool>> predicate);
}

public class MongoCrossTenantRepository<T> : ICrossTenantRepository<T> where T : IDbEntity
{
    private readonly IDatabaseClient _databaseClient;
    private readonly MongoEntityConfiguration<T> _entityConfiguration;

    public MongoCrossTenantRepository(IDatabaseClient databaseClient, MongoEntityConfiguration<T> entityConfiguration)
    {
        _databaseClient = databaseClient;
        _entityConfiguration = entityConfiguration;
    }

    public async Task<IList<T>> Query(IList<string> tenantIds, Expression<Func<T, bool>> predicate)
    {
        var collections = await _databaseClient.GetCrossTenantCollectionAsync<T>(_entityConfiguration.CollectionName, tenantIds).ConfigureAwait(false);
        return await collections.FindAsync<T>(predicate).ConfigureAwait(false);
    }
}

