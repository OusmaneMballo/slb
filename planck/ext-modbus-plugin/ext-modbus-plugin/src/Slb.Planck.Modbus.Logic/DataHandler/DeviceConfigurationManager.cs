using Modbus.Repository.Services;
using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.ConversionHandler;
using System.Text.Json;

namespace Slb.Planck.Modbus.Logic.DataHandler;

public class DeviceConfigurationManager : IDeviceConfigurationManager
{
    private readonly IDeviceConfigurationService _deviceConfigurationRepositoryService;
    private readonly ILogger _logger;

    public DeviceConfigurationManager(
        IDeviceConfigurationService deviceConfigurationRepositoryService,
        ILogger logger
    )
    {
        _deviceConfigurationRepositoryService = deviceConfigurationRepositoryService.ThrowIfNull(nameof(deviceConfigurationRepositoryService));
        _logger = logger.ThrowIfNull(nameof(logger));
    }

    public async Task<string> Create(string userName, string title, string configuration, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"DeviceConfigurationManager - Create device configuration: {title}");

        if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(configuration)) { throw new ArgumentNullException(nameof(title), nameof(configuration)); }
        var jsonStringConfiguration = JsonSerializer.Serialize(configuration);
        return await _deviceConfigurationRepositoryService.AddAsync(string.Empty, title, jsonStringConfiguration, cancellationToken);

    }

    public void Delete(string id, CancellationToken cancellationToken)
    {
        _deviceConfigurationRepositoryService.DeleteConfiguration(id, cancellationToken);
        _logger.LogInformation($"DeviceConfigurationManager - delete device configuration Id: {id}");
    }

    public async Task<DeviceConfiguration> Get(string id, CancellationToken cancellationToken)
    {
        _logger.LogInformation($"DeviceConfigurationManager - get device configuration Id: {id}");
        var deviceConfig = await _deviceConfigurationRepositoryService.GetConfigurationByIdAsync(id, cancellationToken);
        if (deviceConfig == null){ return null; }

        return RequestHandlers.Handle(deviceConfig);
    }

    public async Task<List<DeviceConfiguration>> GetAll(CancellationToken cancellationToken)
    {
        _logger.LogInformation($"DeviceConfigurationManager - get all device configurations");

        return RequestHandlers.Handle(await _deviceConfigurationRepositoryService.GetAllAsync(cancellationToken));
    }
}
