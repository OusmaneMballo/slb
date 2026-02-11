using Newtonsoft.Json;

using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.DataHandler;
using Slb.Planck.Modbus.Logic.ServiceClients;
using Slb.Planck.Modbus.Logic.Utility;

namespace Slb.Planck.Modbus.Logic.Configuration;

public class ModbusManager : IModbusManager, IDisposable
{
    private readonly IDeviceManager _deviceManager;
    private readonly IActiveWellWatcher _activeWellWatcher;
    private readonly IConfigurationChecker _configurationChecker;
    private readonly IConfigurationConverter _configurationConverter;
    private readonly ILogger _logger;

    private bool _disposed = false;

    public ModbusManager(
        IDeviceManager deviceManager,
        IActiveWellWatcher activeWellWatcher,
        IConfigurationChecker configurationChecker,
        IConfigurationConverter configurationConverter,
        ILogger logger)
    {
        _deviceManager = deviceManager.ThrowIfNull(nameof(deviceManager));
        _activeWellWatcher = activeWellWatcher.ThrowIfNull(nameof(activeWellWatcher));
        _configurationChecker = configurationChecker.ThrowIfNull(nameof(configurationChecker));
        _configurationConverter = configurationConverter.ThrowIfNull(nameof(configurationConverter));
        _logger = logger.ThrowIfNull(nameof(logger));

        _activeWellWatcher.WellStateChangedEvent += OnWellStateChangedEvent;
    }

    public Device Create(string name, string ipAddress, int portNumber, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"ModbusManager - Create device");
        if (string.IsNullOrEmpty(ipAddress) || string.IsNullOrEmpty(name) || portNumber == 0)
        {
            throw new ArgumentException($"Arguments are not valid ({nameof(name)}, {nameof(ipAddress)}, {nameof(portNumber)})");
        }
        return _deviceManager.Create(name, ipAddress, portNumber, cancellationToken);
    }

    public Device Update(Device device, ref List<string> errors, CancellationToken cancellationToken)
    {
        if (device == null || string.IsNullOrEmpty(device.Id))
        {
            errors.Add("Invalid device");
            return null;
        }

        var msgs = _configurationChecker.Check(device.Configuration);
        if (msgs.Count > 0)
        {
            errors.AddRange(msgs);
            return null;
        }

        LogConfiguration(device);
        var configuration = _configurationConverter.ConvertToXml(device.Configuration);
        return _deviceManager.Update(device, configuration, cancellationToken);
    }

    public Device Get(string deviceId, CancellationToken cancellationToken)
    {

        var device = _deviceManager.Get(deviceId, cancellationToken);
        return device;
    }

    public void Delete(string deviceId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(deviceId)) throw new ArgumentNullException(nameof(deviceId));
        _deviceManager.Delete(deviceId, cancellationToken);
    }

    public IEnumerable<Device> GetAll(CancellationToken cancellationToken)
    {
        return _deviceManager.GetAll(cancellationToken);
    }

    public bool StartAcquisition(string deviceId, CancellationToken cancellationToken)
    {

        if (string.IsNullOrEmpty(deviceId)) throw new ArgumentNullException(nameof(deviceId));
        var result = _deviceManager.StartAcquisition(deviceId, cancellationToken);

        return result;
    }

    public bool StopAcquisition(string deviceId, CancellationToken cancellationToken)
    {

        if (string.IsNullOrEmpty(deviceId)) throw new ArgumentNullException(nameof(deviceId));
        var result = _deviceManager.StopAcquisition(deviceId, cancellationToken);

        return result;
    }

    public void ConfigureTimeDataPublication(string deviceId, bool enable, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"ModbusDeviceManager - {(enable ? "enable" : "disable")} time data publishing device: {deviceId}");

        if (string.IsNullOrEmpty(deviceId)) throw new ArgumentNullException(nameof(deviceId));

        _deviceManager.UpdateDeviceState(deviceId, DeviceState.Running, cancellationToken);
    }

    public byte[] GetConfiguration(string deviceId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(deviceId)) throw new ArgumentNullException(nameof(deviceId));

        _logger.LogInformation($"ModbusDeviceManager - get configuration for device: {deviceId}");

        var device = _deviceManager.Get(deviceId, cancellationToken);

        return Utilities.GetConfigurationBuffer(device?.Configuration);
    }

    private void OnWellStateChangedEvent(object sender, EventArgs e)
    {
        _logger.LogWarning("ModbusDeviceManager - Well state has changed, stop all devices");
        var cancellationToken = new CancellationToken();
        var _devices = _deviceManager.GetAll(cancellationToken);
        foreach (var device in _devices)
        {
            if (device.State == DeviceState.Running)
            {
                _deviceManager.StopAcquisition(device.Id, cancellationToken);
            }
        }
    }

    private void LogConfiguration(Device device)
    {
        _logger.LogInformation("ModbusDeviceManager - Update Device Configuration{@device}",device);
    }

    #region IDisposable
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _activeWellWatcher.WellStateChangedEvent -= OnWellStateChangedEvent;
            }

            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~ModbusManager()
    {
        Dispose(false);
    }
    #endregion
}