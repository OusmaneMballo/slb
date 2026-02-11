namespace Slb.Planck.Modbus.Logic.AuditTrail;

/// <summary>
/// Service to send product usage logs
/// </summary>
public interface IAuditTrailService
{
    /// <summary>
    /// log the action: modbus device created 
    /// </summary>
    /// <param name="id">uuid of the modbus device</param>
    /// <param name="address">the ip address of the PLC</param>
    void LogDeviceCreated(string id, string address, int port);

    /// <summary>
    /// log the action: modbus connection started
    /// </summary>
    /// <param name="id">uuid of the modbus device</param>
    void LogDeviceStarted(string id);

    /// <summary>
    /// log the action: modbus connection stopped 
    /// </summary>
    /// <param name="id">uuid of the modbus device</param>
    void LogDeviceStopped(string id);

    /// <summary>
    /// log the action: modbus device deleted
    /// </summary>
    /// <param name="id"></param>
    void LogDeviceDeleted(string id);
}
