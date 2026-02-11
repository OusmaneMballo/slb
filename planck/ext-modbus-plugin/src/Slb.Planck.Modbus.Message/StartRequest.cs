namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Request to start an acquisition
/// </summary>
public class StartRequest
{
    /// <summary>
    /// the id of device to start
    /// </summary>  
    public string DeviceId { get; set; }
}