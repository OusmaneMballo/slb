namespace Slb.Planck.Modbus.Messages
{
    /// <summary>
    /// Request to delete a device
    /// </summary>
    public class DeleteDeviceRequest
    {
        /// <summary>
        /// The device id to delete
        /// </summary>
        public string DeviceId { get; set; }
    }
}
