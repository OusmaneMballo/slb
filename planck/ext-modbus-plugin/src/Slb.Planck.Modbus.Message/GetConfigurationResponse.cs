using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Answer to a Get Configuration request
/// </summary>
public class GetConfigurationResponse
{
    /// <summary>
    /// Device configuration
    /// </summary>
    public DeviceConfiguration Configuration { get; set; }
}
