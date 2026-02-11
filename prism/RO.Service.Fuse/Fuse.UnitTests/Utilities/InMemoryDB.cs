using Slb.Prism.RO.Service.Fuse.WebApi.DB;

namespace Slb.Prism.RO.Service.Fuse.UnitTests.Utilities;

public class InMemoryDB<T> : IRepository<T> where T : IDbEntity
{
    private readonly List<T> _items;

    public InMemoryDB()
    {
        _items = new List<T>();
    }

    public Task<T> Create(T item, CancellationToken cancellationToken = default)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        if (_items.Any(i => i.Id == item.Id))
        {
            throw new ArgumentException($"Item with ID '{item.Id}' already exists.");
        }

        _items.Add(item);
        return Task.FromResult(item);
    }

    public Task Delete(string id, CancellationToken cancellationToken = default)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        if (item == null)
        {
            throw new ArgumentException($"Item with ID '{id}' does not exist.");
        }

        _items.Remove(item);
        return Task.CompletedTask;
    }

    public Task<T> Get(string id, CancellationToken cancellationToken = default)
    {
        var item = _items.FirstOrDefault(i => i.Id == id);
        return Task.FromResult(item);
    }

    public Task<bool> Exists(string id, CancellationToken cancellationToken = default)
    {
        var exists = _items.Any(i => i.Id == id);
        return Task.FromResult(exists);
    }

    public Task<T> Update(T item, CancellationToken cancellationToken = default)
    {
        if (item == null)
        {
            throw new ArgumentNullException(nameof(item));
        }

        var existingItem = _items.FirstOrDefault(i => i.Id == item.Id);
        if (existingItem == null)
        {
            throw new ArgumentException($"Item with ID '{item.Id}' does not exist.");
        }

        _items.Remove(existingItem);
        _items.Add(item);
        return Task.FromResult(item);
    }

    public IQueryable<T> Query()
    {
        return _items.AsQueryable();
    }
}
