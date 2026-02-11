using System.Collections.Generic;
using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Answer to a get all configurations request
/// </summary>
public class GetConfigurationsResponse
{
    /// <summary>
    /// List of device configurations
    /// </summary>
    public List<DeviceConfiguration> DeviceConfigurations { get; set; } = new List<DeviceConfiguration>();
}
