namespace Slb.Planck.Modbus.Logic.Connection;

/// <summary>
/// contract for connection service
/// handle the Modbus drivers
/// </summary>
public interface IModbusDriverClientFactory
{
    ModbusDriverClient CreateClient(string id,string deviceName, string address, int port);
}