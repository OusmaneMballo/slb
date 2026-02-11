
using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// The answer to a Get Device request
/// </summary>
public class GetDeviceResponse
{
    /// <summary>
    /// the requested Device 
    /// </summary>
    public Device Device { get; set; }
}