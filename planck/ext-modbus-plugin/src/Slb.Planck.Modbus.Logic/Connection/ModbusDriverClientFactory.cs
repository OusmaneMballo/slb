using Microsoft.Extensions.Options;
using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Logic.DataPublish;

namespace Slb.Planck.Modbus.Logic.Connection;

public class ModbusDriverClientFactory : IModbusDriverClientFactory
{
    private readonly IOptions<LogOptions> _logOptions;
    private readonly IOptions<ModbusOptions> _modbusOptions;
    private readonly ITimeDataPublisher _timeDataPublisher;
    private readonly ILogger _logger;

    public ModbusDriverClientFactory(
        ITimeDataPublisher timeDataPublisher,
        IOptions<ModbusOptions> modbusOptions,
        IOptions<LogOptions> logOptions,
        ILogger logger)
    {
        _timeDataPublisher = timeDataPublisher.ThrowIfNull<ITimeDataPublisher>(nameof(timeDataPublisher));
        _modbusOptions = modbusOptions.ThrowIfNull<IOptions<ModbusOptions>>(nameof(logOptions));
        _logOptions = logOptions.ThrowIfNull<IOptions<LogOptions>>(nameof(logOptions));
        _logger = logger.ThrowIfNull<ILogger>(nameof(logger));
    }

    public ModbusDriverClient CreateClient(string id, string deviceName, string address, int port)
    {
        try
        {
            var client = new ModbusDriverClient(_timeDataPublisher, _modbusOptions, _logOptions, _logger);
            if (client.Init(id, deviceName, address, port))
            {
                return client;
            }
            client.Dispose();
        }
        catch (Exception err)
        {
            _logger.LogInformation($"ModbusDriverClientFactory - Failed to create Client for {address}:{port}. {err.Message}");
        }
        return null;
    }
}
