using Modbus.Repository.Domains;
using Modbus.Repository.Repositories;

namespace Modbus.Repository.Services
{
    /// <summary>
    /// Implementation of the IDeviceConfigurationService
    /// </summary>
    public class DeviceConfigurationService : IDeviceConfigurationService
    {
        private readonly IDeviceConfigurationRepository _deviceConfigurationRepository;

        /// <summary>
        /// DeviceConfigurationService constructor
        /// </summary>
        /// <param name="deviceConfigurationRepository"></param>
        public DeviceConfigurationService(IDeviceConfigurationRepository deviceConfigurationRepository)
        {
            _deviceConfigurationRepository = deviceConfigurationRepository;
        }

        /// <summary>
        /// Service add device configuration
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="title"></param>
        /// <param name="configuration"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<string> AddAsync(string userName, string title, string configuration, CancellationToken cancellationToken)
        {
            if (title == null || configuration == null) throw new ArgumentNullException(nameof(title), nameof(configuration));

            var deviceConfiguration = new DeviceConfiguration(Guid.NewGuid().ToString(), userName, title, configuration);
            return await _deviceConfigurationRepository.AddAsync(deviceConfiguration, cancellationToken);
        }

        /// <summary>
        /// Delete by id DeviceConfiguration service
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        public void DeleteConfiguration(string id, CancellationToken cancellationToken)
        {
            if (id == null) throw new ArgumentNullException(nameof(id));
            _deviceConfigurationRepository.Delete(id, cancellationToken);
        }

        /// <summary>
        /// Get all DeviceCOnfigurations service
        /// </summary>
        /// <returns></returns>
        /// <param name="cancellationToken"></param>
        public Task<List<DeviceConfiguration>> GetAllAsync(CancellationToken cancellationToken)
        {
            return _deviceConfigurationRepository.GetAllAsync(cancellationToken);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public async Task<DeviceConfiguration> GetConfigurationByIdAsync(string id, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(id)) throw new ArgumentNullException(nameof(id));

            var config = await _deviceConfigurationRepository.GetByIdAsync(id, cancellationToken);
            return config;
        }
    }
}
