using Modbus.Repository.Domains;
using Modbus.Repository.Repositories;

namespace Modbus.Repository.Services;

/// <summary>
/// Implementation of the Device Repository Service
/// </summary>
public class DeviceRepositoryService : IDeviceRepositoryService
{
    private readonly IDeviceRepository _repository;

    /// <summary>
    /// default constructor
    /// </summary>
    /// <param name="deviceRepository"></param>
    public DeviceRepositoryService(IDeviceRepository deviceRepository)
    {
        _repository = deviceRepository;
    }

    /// <summary>
    /// Create a new Device
    /// </summary>
    /// <param name="device"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public async Task<string> AddDeviceAsync(Device device, CancellationToken cancellationToken)
    {
        if (device == null) throw new ArgumentNullException(nameof(device));

        await _repository.AddAsync(device, cancellationToken);
        return device.Id;
    }

    /// <summary>
    /// Remove an existing Device
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="cancellationToken"></param>
    public void DeleteDevice(string deviceId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(deviceId)) return;
        _repository.Delete(deviceId, cancellationToken);
    }

    /// <summary>
    /// return all devices
    /// </summary>
    /// <param name="cancellationToken"></param>
    public Task<List<Device>> GetAllDevicesAsync(CancellationToken cancellationToken)
    {
        return _repository.GetAllAsync(cancellationToken);
    }

    /// <summary>
    /// return the device with the given id
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="cancellationToken"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <return></return>
    public Task<Device> GetDeviceByIdAsync(string deviceId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(deviceId)) throw new ArgumentNullException(nameof(deviceId));

        var device = _repository.GetByIdAsync(deviceId, cancellationToken);
        return device;
    }

    /// <summary>   
    /// return the address of a device
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="cancellationToken"></param>
    /// <exception cref="ArgumentNullException"></exception>
    /// <return></return>
    public string GetFullDeviceAddress(string deviceId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(deviceId)) throw new ArgumentNullException(nameof(deviceId));

        var device = _repository.GetByIdAsync(deviceId, cancellationToken);
        var fullAddress = (device != null) ? $"{device.Result.IpAddress}:{device.Result.PortNumber}" : "";

        return fullAddress;
    }

    /// <summary>
    /// Modify an existing device
    /// </summary>
    /// <param name="device"></param>
    /// <param name="cancellationToken"></param>
    public void UpdateDeviceAsync(Device device, CancellationToken cancellationToken)
    {
        _repository.UpdateAsync(device, cancellationToken);
    }
}
