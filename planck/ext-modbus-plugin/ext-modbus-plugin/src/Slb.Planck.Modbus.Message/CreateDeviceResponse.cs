
using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Messages
{
    /// <summary>
    /// Response to a CreateDeviceRequest
    /// </summary>
	public class CreateDeviceResponse
	{
        /// <summary>
        /// The device that was created
        /// </summary>
        public Device device { get; set; }
    }
}