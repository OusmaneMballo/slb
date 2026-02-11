using Modbus.Repository.Domains;

namespace Modbus.Repository.Services;

/// <summary>
/// Contract for the Device Repository Service 
/// </summary>
public interface IDeviceRepositoryService
{
    /// <summary>   
    /// return a Device with the given id
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="cancellationToken"></param>
    Task<Device> GetDeviceByIdAsync(string deviceId, CancellationToken cancellationToken);

    /// <summary>   
    /// return all Devices
    /// </summary>
    /// <param name="cancellationToken"></param>
    Task<List<Device>> GetAllDevicesAsync(CancellationToken cancellationToken);

    /// <summary>   
    /// create a new Device
    /// </summary>
    /// <param name="device"></param>
    /// <param name="cancellationToken"></param>
    Task<string> AddDeviceAsync(Device device, CancellationToken cancellationToken);

    /// <summary>   
    /// Update an existing Device
    /// </summary>
    /// <param name="device"></param>
    /// <param name="cancellationToken"></param>
    void UpdateDeviceAsync(Device device, CancellationToken cancellationToken);

    /// <summary>   
    /// Remove an existing Device
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="cancellationToken"></param>
    void DeleteDevice(string deviceId, CancellationToken cancellationToken);

    /// <summary>   
    /// return the address of a device
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="cancellationToken"></param>
    string GetFullDeviceAddress(string deviceId, CancellationToken cancellationToken);
}
