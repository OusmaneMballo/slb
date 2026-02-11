using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Update a device
/// </summary>
public class UpdateDeviceRequest
{
    /// <summary>
    /// the requested Device 
    /// </summary>
    public Device Device { get; set; }
}