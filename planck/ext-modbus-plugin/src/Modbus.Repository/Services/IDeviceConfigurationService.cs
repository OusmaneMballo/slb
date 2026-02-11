using Modbus.Repository.Domains;

namespace Modbus.Repository.Services;

/// <summary>
/// Contract for the DeviceConfiguration Repository Service 
/// </summary>
public interface IDeviceConfigurationService
{
    /// <summary>
    /// Add a new device configuration
    /// </summary>
    /// <param name="userName"></param>
    /// <param name="title"></param>
    /// <param name="configuration"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<string> AddAsync(string userName, string title, string configuration, CancellationToken cancellationToken);

    /// <summary>
    /// Get All DeviceConfigurations from the database
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<List<DeviceConfiguration>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Get a DeviceConfiguration by the Id gived
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<DeviceConfiguration> GetConfigurationByIdAsync(string id, CancellationToken cancellationToken);

    /// <summary>
    /// Delete a DeviceConfiguration by the Id gived
    /// </summary>
    /// <param name="id"></param>
    /// <param name="cancellationToken"></param>
    void DeleteConfiguration(string id, CancellationToken cancellationToken);
}
