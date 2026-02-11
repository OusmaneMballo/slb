using System.Collections.Generic;
using System.Linq;

using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Response to a GetDevicesRequest
/// </summary>
public class GetDevicesResponse
{
    /// <summary>
    /// list of available devices
    /// </summary>
    public IEnumerable<Device> Devices { get; set; } = Enumerable.Empty<Device>();
}
