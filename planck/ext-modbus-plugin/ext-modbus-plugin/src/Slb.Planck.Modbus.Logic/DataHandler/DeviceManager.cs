using Modbus.Repository.Services;
using Newtonsoft.Json;
using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.Connection;
using Slb.Planck.Modbus.Logic.ConversionHandler;
using DeviceInfo = Modbus.Repository.Domains.Device;
using DeviceStateInfo = Modbus.Repository.Domains.DeviceState;

namespace Slb.Planck.Modbus.Logic.DataHandler;

public class DeviceManager : IDeviceManager
{
    private readonly IModbusConnectionService _modbusConnectionService;
    private readonly IDeviceRepositoryService _deviceDataService;
    private readonly ILogger _logger;

    public DeviceManager(
        IModbusConnectionService modbusConnectionService,
        IDeviceRepositoryService deviceDataService,
        ILogger logger)
    {
        _modbusConnectionService = modbusConnectionService.ThrowIfNull(nameof(modbusConnectionService));
        _deviceDataService = deviceDataService.ThrowIfNull(nameof(deviceDataService));
        _logger = logger.ThrowIfNull(nameof(logger));
    }

    public Device Create(string name, string ipAddress, int portNumber, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(ipAddress) || string.IsNullOrEmpty(name) || portNumber == 0)
        {
            throw new ArgumentException($"Arguments are not valid ({nameof(name)}, {nameof(ipAddress)}, {nameof(portNumber)})");
        }

        _logger.LogInformation($"DeviceManager - Create device: {ipAddress}:{portNumber}");

        try
        {
            var id = Guid.NewGuid().ToString();
            var result = _modbusConnectionService.Create(id, name, ipAddress, portNumber);
            if (result)
            {
                var device = new DeviceInfo(id, name, ipAddress, portNumber, DeviceStateInfo.Draft, string.Empty);
                _deviceDataService.AddDeviceAsync(device, cancellationToken);
                _logger.LogInformation("DeviceManager - Device successfully created.");
                return RequestHandlers.Handle(device);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"DeviceManager - Device creation error:{ex.Message}");
        }

        return null;
    }

    public void Delete(string deviceId, CancellationToken cancellationToken)
    {

        if (string.IsNullOrEmpty(deviceId)) throw new ArgumentNullException(nameof(deviceId));

        try
        {
            _logger.LogInformation($"DeviceManager - Deleting... device: {deviceId}");
            var device = RequestHandlers.Handle(_deviceDataService.GetDeviceByIdAsync(deviceId, cancellationToken).Result);
            if (device != null)
            {
                if (device.State == DeviceState.Running)
                {
                    _modbusConnectionService.Stop(deviceId);
                }
                _modbusConnectionService.Delete(deviceId);

                _deviceDataService.DeleteDevice(deviceId, cancellationToken);
                _logger.LogInformation($"DeviceManager - device: {deviceId} deleted");
            }
            else
            {
                _logger.LogInformation($"DeviceManager - device '{deviceId}' does not exist");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError($"DeviceManager - Delete Exception: {ex.Message}");
        }
    }

    public Device Get(string deviceId, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"DeviceManager - Get device '{deviceId}'");

        var device = RequestHandlers.Handle(_deviceDataService.GetDeviceByIdAsync(deviceId, cancellationToken).Result);
        return device;
    }

    public IEnumerable<Device> GetAll(CancellationToken cancellationToken)
    {
        _logger.LogInformation("DeviceManager - Get all devices");
        var devices = RequestHandlers.Handle(_deviceDataService.GetAllDevicesAsync(cancellationToken).Result);
        return devices;
    }

    public bool StartAcquisition(string deviceId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(deviceId)) throw new ArgumentNullException(nameof(deviceId));
        _logger.LogInformation($"DeviceManager - Start device: {deviceId}");

        var result = _modbusConnectionService.Start(deviceId);
        if (result)
        {
            UpdateDeviceState(deviceId, DeviceState.Running, cancellationToken);
        }
        return result;
    }

    public bool StopAcquisition(string deviceId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(deviceId)) throw new ArgumentNullException(nameof(deviceId));
        _logger.LogInformation($"DeviceManager - Stop device: {deviceId}");

        var deviceFromRepository = _deviceDataService.GetDeviceByIdAsync(deviceId, cancellationToken).GetAwaiter().GetResult();
        var deviceFromDriver = _modbusConnectionService.GetClientById(deviceId);
        if (deviceFromRepository == null || deviceFromDriver == null)
        {
            throw new InvalidOperationException($"ModbusDeviceManager - device '{deviceId}' does not exist.");
        }
        var result = _modbusConnectionService.Stop(deviceId);
        if (result)
        {
            UpdateDeviceState(deviceId, DeviceState.Ready, cancellationToken);
        }
        return result;
    }

    public Device Update(Device device, string xmlConfiguration, CancellationToken cancellationToken)
    {
        if (device == null || string.IsNullOrEmpty(device.Id))
        {
            throw new InvalidOperationException($"DeviceManager - bad device id.");
        }

        if (string.IsNullOrEmpty(xmlConfiguration))
        {
            throw new InvalidOperationException($"DeviceManager - XML configuration format");
        }

        try
        {
            _logger.LogInformation($"DeviceManager - Update device '{device.Id}'");
            var deviceFromRepository = _deviceDataService.GetDeviceByIdAsync(device.Id, cancellationToken).GetAwaiter().GetResult();
            var deviceFromDriver = _modbusConnectionService.GetClientById(device.Id);
            var restart = false;

            if (deviceFromRepository == null || deviceFromDriver == null)
            {
                throw new InvalidOperationException($"DeviceManager - device '{device.Id}' does not exist.");
            }

            if (deviceFromRepository.state == DeviceStateInfo.Running)
            {
                restart = true;
                _modbusConnectionService.Stop(device.Id);
            }

            if (device.Configuration == null)
            {
                throw new InvalidOperationException($"DeviceManager - device '{device.Id}' configuration is null.");
            }

            if (!_modbusConnectionService.Update(device.Id, xmlConfiguration))
            {
                _logger.LogInformation($"DeviceManager - Update device '{device.Id}' Failed");
            }
            deviceFromRepository.Configuration = JsonConvert.SerializeObject(device.Configuration);
            deviceFromRepository.state = DeviceStateInfo.Ready;

            if (restart)
            {
                _modbusConnectionService.Start(device.Id);
                deviceFromRepository.state = DeviceStateInfo.Running;
            }

            _deviceDataService.UpdateDeviceAsync(deviceFromRepository, cancellationToken);

            return RequestHandlers.Handle(deviceFromRepository);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"DeviceManager - Update device '{device.Id}' Exception: {ex.Message}");
        }
    }

    public void UpdateDeviceState(string deviceId, DeviceState newState, CancellationToken cancellationToken)
    {
        if (deviceId == null) throw new ArgumentNullException(nameof(deviceId));

        var device = _deviceDataService.GetDeviceByIdAsync(deviceId, cancellationToken).Result;
        if (device != null)
        {
            _logger.LogInformation($"DeviceManager - UpdateDeviceState: {device.state} to {newState}");
            device.state = RequestHandlers.Handle(newState);
            _deviceDataService.UpdateDeviceAsync(device, cancellationToken);
        }
        else
        {
            _logger.LogInformation($"DeviceManager - UpdateDeviceState: {deviceId} not found");
        }
    }

}
