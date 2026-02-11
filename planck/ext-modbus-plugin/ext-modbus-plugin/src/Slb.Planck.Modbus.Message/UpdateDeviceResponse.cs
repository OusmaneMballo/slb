using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Messages;
/// <summary>
/// Update device response
/// </summary>
public class UpdateDeviceResponse
{
    /// <summary>
    /// Update device object
    /// </summary>
    public Device Device { get; set; }
}
