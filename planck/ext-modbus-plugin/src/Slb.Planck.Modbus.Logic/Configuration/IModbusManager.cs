
namespace Slb.Planck.Modbus.Logic.Configuration
{
    public interface IModbusManager
    {
        /// <summary>
        /// Create a new device
        /// </summary>
        /// <param name="name"></param>
        /// <param name="ipAddress"></param>
        /// <param name="portNumber"></param>
        /// <param name="fileContent"></param>
        /// <param name="cancellationToken"></param>
        /// <returns>Device</returns>
        Device Create(string name, string ipAddress, int portNumber, CancellationToken cancellationToken);

        /// <summary>
        /// Update a device
        /// </summary>
        /// <param name="device"></param>
        /// <param name="cancellationToken"></param>
        /// <returns> Device updated </returns>
        Device Update(Device device, ref List<string> errors, CancellationToken cancellationToken);

        /// <summary>
        /// Return the device corresponding to the id
        /// </summary>
        /// <param name="deviceId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns>Device</returns>
        Device Get(string deviceId, CancellationToken cancellationToken);

        /// <summary>
        /// Return the devices
        /// </summary>
        /// <param name="cancellationToken"></param>
        /// <returns> IEnumerable<Device> </returns>
        IEnumerable<Device> GetAll(CancellationToken cancellationToken);

        /// <summary>
        /// Delete a device
        /// </summary>
        /// <param name="deviceId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns> void </returns>
        void Delete(string deviceId, CancellationToken cancellationToken);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="deviceId"></param>
        /// <returns></returns>
        bool StartAcquisition(string deviceId, CancellationToken cancellationToken);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="deviceId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        bool StopAcquisition(string deviceId, CancellationToken cancellationToken);

        /// <summary>
        /// enable/disable data publish to time data service
        /// </summary>
        /// <param name="deviceId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
		void ConfigureTimeDataPublication(string deviceId, bool enable, CancellationToken cancellationToken);

        /// <summary>
        /// return the configuration of the device
        /// </summary>
        /// <param name="deviceId"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        byte[] GetConfiguration(string deviceId, CancellationToken cancellationToken);
    }
}
