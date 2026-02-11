namespace Slb.Planck.Modbus.Logic.DataHandler;

public interface IDeviceManager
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
    Device Update(Device device, string xmlConfiguration, CancellationToken cancellationToken);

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
    /// <param name="cancellationToken"></param>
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
    /// 
    /// </summary>
    /// <param name="deviceId"></param>
    /// <param name="newState"></param>
    /// <param name="cancellationToken"></param>
    void UpdateDeviceState(string deviceId, DeviceState newState, CancellationToken cancellationToken);
}
