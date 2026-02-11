using Newtonsoft.Json;

using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Logic.Connection;
using Slb.Planck.Modbus.Messages.Objects;

using DBDomain = Modbus.Repository.Domains;
using Modbus.Repository.Services;

namespace Slb.Planck.Modbus.BackgroundServices;

internal class ServiceConnectionInitializer : IHostedService
{
    private readonly IModbusConnectionService _modbusConnectionService;
    private readonly IDeviceRepositoryService _deviceRepositoryService;
    private readonly IConfigurationConverter _configurationConverter;
    private readonly ILogger _logger;

    public ServiceConnectionInitializer(
        IModbusConnectionService modbusConnectionService,
        IDeviceRepositoryService deviceRepositoryService,
        IConfigurationConverter configurationConverter,
        ILogger logger)
    {
        _modbusConnectionService = modbusConnectionService.ThrowIfNull(nameof(modbusConnectionService));
        _deviceRepositoryService = deviceRepositoryService.ThrowIfNull(nameof(deviceRepositoryService));
        _configurationConverter = configurationConverter.ThrowIfNull(nameof(configurationConverter));
        _logger = logger.ThrowIfNull(nameof(logger));
    }

    /// <summary>
    /// Start working thread
    /// </summary>
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("StartupService - Initialization.");
        try
        {
            await CreateDevicesAsync(cancellationToken);
            await StartDevicesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "StartupService - Initialization error: ", ex.Message);
        }
    }

    /// <summary>
    /// Stop working thread
    /// </summary>
    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    private async Task CreateDevicesAsync(CancellationToken stoppingToken)
    {
        var devices = await _deviceRepositoryService.GetAllDevicesAsync(stoppingToken);
        if (devices.Count != 0)
        {
            _logger.LogInformation($"StartupService - Create {devices.Count} device.");
            foreach (var device in devices)
            {
                CreateDevice(device);
            }
        }
        else
        {
            _logger.LogInformation("StartupService - No device to create.");
        }
        await Task.CompletedTask;
    }

    private async Task StartDevicesAsync(CancellationToken stoppingToken)
    {
        var devices = await _deviceRepositoryService.GetAllDevicesAsync(stoppingToken);
        if (devices.Count != 0)
        {
            foreach (var device in devices)
            {
                StartDevice(device, stoppingToken);
            }
            _logger.LogInformation("StartupService - Initialization successful.");
        }
    }

    private void CreateDevice(DBDomain.Device device)
    {
        if (_modbusConnectionService.Create(device.Id, device.Name, device.IpAddress, device.PortNumber) &&
                        !string.IsNullOrEmpty(device.Configuration))
        {
            var config = JsonConvert.DeserializeObject<ModbusConfig>(device.Configuration);
            var xmlConfiguration = _configurationConverter.ConvertToXml(config);
            _modbusConnectionService.Update(device.Id, xmlConfiguration);
        }
    }

    private void StartDevice(DBDomain.Device device, CancellationToken stoppingToken)
    {
        try
        {
            if (device.state == DBDomain.DeviceState.Running)
            {
                _modbusConnectionService.Start(device.Id);
            }
        }
        catch (Exception er)
        {
            _logger.LogInformation($"StartupService - Error starting device {device.Id}:{er.Message}");
            device.state = DBDomain.DeviceState.Ready;
            _deviceRepositoryService.UpdateDeviceAsync(device, stoppingToken);
        }
    }
}
