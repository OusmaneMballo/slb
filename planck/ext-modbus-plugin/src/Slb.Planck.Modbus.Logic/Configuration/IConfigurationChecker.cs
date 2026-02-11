using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Logic.Configuration;

/// <summary>
/// contract for the check of the modbus configuration
/// </summary>
public interface IConfigurationChecker
{
    /// <summary>
    /// validate a given configuration
    /// </summary>
    IList<string> Check(ModbusConfig config);
}

