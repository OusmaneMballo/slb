namespace PluginName.Repository.Repositories;
public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity> GetByIdAsync(string id);
    Task<IEnumerable<TEntity>> GetAllAsync();
    Task AddAsync(TEntity entity);
    void UpdateAsync(TEntity entity);
    void Delete(TEntity entity);
}

