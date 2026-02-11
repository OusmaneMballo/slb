using System.Collections.Generic;

using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Response to a GetChannelDataRequest
/// </summary>
public class GetChannelDataResponse
{
	/// <summary>
	///	the id of device
	///	</summary>
	public string DeviceID { get; set; }

	/// <summary>
	/// the data associated with the given device
	/// </summary>
	public ICollection<ModbusChannelData> ChannelData { get; set; }
}