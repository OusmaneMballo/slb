namespace Slb.Planck.Modbus.Logic.DataHandler
{
    public interface IDeviceConfigurationManager
    {
        /// <summary>
        /// Create a new device configuration
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="title"></param>
        /// <param name="configuration"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<string> Create(string userName, string title, string configuration, CancellationToken cancellationToken);

        /// <summary>
        /// Get all the device configurations
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<List<DeviceConfiguration>> GetAll(CancellationToken cancellationToken);

        /// <summary>
        /// Get a device configuration by Id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<DeviceConfiguration> Get(string id, CancellationToken cancellationToken);

        /// <summary>
        /// Delete a device configuration by Id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        void Delete(string id, CancellationToken cancellationToken);
    }
}
