namespace Slb.Planck.Modbus.Logic.Connection;

/// <summary>
/// contract for connection service
/// handle the Modbus drivers
/// </summary>
public interface IModbusConnectionService
{
    /// <summary>
    /// init a modbus driver client
    /// </summary>
    /// <param name="id"></param>
    /// <param name="address"></param>
    /// <param name="port"></param>
    bool Create(string id, string deviceName, string address, int port);

    /// <summary>
    /// get modbus device from driver
    /// </summary>
    /// <param name="id"></param>
    ModbusDriverClient GetClientById(string id);

    /// <summary>
    /// Update config of a client
    /// </summary>
    /// <param name="id"></param>
    /// <param name="config"></param>
    bool Update(string id, string config);

    /// <summary>
    /// start acquisition from modbus
    /// </summary>
    /// <param name="request">whether it's preview or not</param>
    bool Start(string id);

    /// <summary>
    /// stop acquisition
    /// </summary>
    bool Stop(string id);

    /// <summary>
    /// destroy the modbus driver client
    /// </summary>
    bool Delete(string id);
}