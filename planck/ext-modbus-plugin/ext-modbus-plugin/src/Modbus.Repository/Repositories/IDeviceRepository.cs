using Modbus.Repository.Domains;

namespace Modbus.Repository.Repositories;

/// <summary>
/// Contract for Database operations
/// </summary>
public interface IDeviceRepository
{
    /// <summary>
    /// returns an entity by id
    /// </summary>
    /// <param name="id">the entiy key</param>
    /// <param name="cancellationToken"></param>
    Task<Device> GetByIdAsync(string id, CancellationToken cancellationToken);

    /// <summary>
    /// returns all entities
    /// </summary>
    /// <param name="cancellationToken"></param>
    Task<List<Device>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// adds a new entity
    /// </summary>
    /// <param name="entity"></param>
    /// <param name="cancellationToken"></param>
    Task AddAsync(Device entity, CancellationToken cancellationToken);

    /// <summary>
    /// Modify an existing entity
    /// </summary>
    /// <param name="entity">the entiy key</param>
    /// <param name="cancellationToken">the entiy key</param>
    void UpdateAsync(Device entity, CancellationToken cancellationToken);

    /// <summary>
    /// remove exising entity
    /// </summary>
    /// <param name="id">the entiy key</param>
    /// <param name="cancellationToken">the entiy key</param>
    void Delete(string id, CancellationToken cancellationToken);
}
