using MongoDB.Driver;

namespace Slb.Prism.RO.Service.Fuse.WebApi.DB;


public interface IRepository<T> where T : IDbEntity
{
    Task<T> Create(T item, CancellationToken cancellationToken = default);
    Task Delete(string id, CancellationToken cancellationToken = default);
    Task<T> Get(string id, CancellationToken cancellationToken = default);
    Task<bool> Exists(string id, CancellationToken cancellationToken = default);
    Task<T> Update(T item, CancellationToken cancellationToken = default);
    IQueryable<T> Query();
}

// Mongo specific methods (encapsulate mongo dependencies)
public interface IMongoRepository<T> : IRepository<T> where T : IDbEntity
{  
    Task<IAsyncCursor<T>> Find(FilterDefinition<T> filter, CancellationToken cancellationToken = default);
}

public class MongoRepository<T> : IMongoRepository<T> where T : IDbEntity
{
    private readonly IMongoCollection<T> _collection;
    private readonly MongoEntityConfiguration<T> _entityConfiguration;

    public MongoRepository(IMongoCollection<T> collection, MongoEntityConfiguration<T> entityConfiguration)
    {
        ArgumentNullException.ThrowIfNull(nameof(collection));
        ArgumentNullException.ThrowIfNull(nameof(entityConfiguration));

        _collection = collection;
        _entityConfiguration = entityConfiguration;
    }

    public async Task<T> Create(T item, CancellationToken cancellationToken = default)
    {
        SetEntityType(item);
        await _collection.InsertOneAsync(item, cancellationToken: cancellationToken).ConfigureAwait(false);
        return item; // item.Id is set
    }

    public async Task Delete(string id, CancellationToken cancellationToken = default)
    {
        await _collection.DeleteOneAsync(entity => entity.Id == id, cancellationToken).ConfigureAwait(false);
    }

    public async Task<T> Get(string id, CancellationToken cancellationToken = default)
    {
        return await _collection.Find(entity => entity.Id == id).FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
    }

    public async Task<bool> Exists(string id, CancellationToken cancellationToken = default)
    {
        return await Get(id, cancellationToken).ConfigureAwait(false) != null;
    }

    public async Task<T> Update(T item, CancellationToken cancellationToken = default)
    {
        SetEntityType(item);

        await _collection.ReplaceOneAsync(entity => entity.Id == item.Id, item, cancellationToken: cancellationToken).ConfigureAwait(false);

        return item;
    }

    public IQueryable<T> Query()
        => _collection.AsQueryable().Where(entity => entity.Type == _entityConfiguration.EntityType);

    public Task<IAsyncCursor<T>> Find(FilterDefinition<T> filter, CancellationToken cancellationToken = default)
        => _collection.FindAsync(filter,
            //new FindOptions<T>() { Limit = 1000  },
            cancellationToken: cancellationToken);

    private void SetEntityType(T item)
    {
        item.Type = _entityConfiguration.EntityType;
    }
}
