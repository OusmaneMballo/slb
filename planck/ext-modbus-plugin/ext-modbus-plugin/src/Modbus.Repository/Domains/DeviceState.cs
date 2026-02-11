namespace Modbus.Repository.Domains
{
    /// <summary>
    /// the different states a device can be in
    /// </summary>
    public enum DeviceState
    {
        /// <summary>
        /// the device has been created and contains no configuration
        /// </summary>
        Draft = 0,

        /// <summary>
        /// the device does nothing but is ready to work
        /// </summary>
        Ready = 1,

        /// <summary>
        /// the device is working
        /// </summary>
        Running = 2,

        /// <summary>
        /// the device encountered an error
        /// </summary>
        Error = 3,

    }
}
