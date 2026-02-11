using Modbus.Repository.Domains;

namespace Modbus.Repository.Repositories
{
    /// <summary>
    /// Contract for Database operations
    /// </summary>
    public interface IDeviceConfigurationRepository
    {
        /// <summary>
        /// returns an entity by id
        /// </summary>
        /// <param name="id">the entiy key</param>
        /// <param name="cancellationToken"></param>
        Task<DeviceConfiguration> GetByIdAsync(string id, CancellationToken cancellationToken);

        /// <summary>
        /// returns all entities
        /// </summary>
        /// <param name="cancellationToken"></param>
        Task<List<DeviceConfiguration>> GetAllAsync(CancellationToken cancellationToken);

        /// <summary>
        /// adds a new entity
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="cancellationToken"></param>
        Task<string> AddAsync(DeviceConfiguration entity, CancellationToken cancellationToken);

        /// <summary>
        /// remove exising entity
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        void Delete(string id, CancellationToken cancellationToken);
    }
}
