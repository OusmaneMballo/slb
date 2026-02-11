
using Slb.Planck.Core.Logging.Abstractions;

using NModbus.Logging;
using NModbus;

namespace Slb.Planck.Modbus.ModbusDriver;

public class ModbusDriverLogger : ModbusLogger
{
    private readonly ILogger _logger;

    public ModbusDriverLogger(ILogger logger) : base(LoggingLevel.Trace)
    {
        _logger = logger;
    }

    protected override void LogCore(LoggingLevel level, string message)
    {
        if (ShouldLog(level))
        {
            _logger.LogInformation($"NModbus: {level} - {message}");
        }
    }
}
