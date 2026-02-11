namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Request to stop modbus acquisition
/// </summary>
public class StopRequest
{
    /// <summary>
    /// id of the device to stop
    /// </summary>
    public string DeviceId { get; set; }
}