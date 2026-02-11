namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Request to get data from a device
/// </summary>
public class GetChannelDataRequest
{
	/// <summary>
	/// The device id to get data from
	/// </summary>
	public string DeviceID { get; set; }
}