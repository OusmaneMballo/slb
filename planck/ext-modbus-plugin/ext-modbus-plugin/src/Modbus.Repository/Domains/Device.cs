namespace Modbus.Repository.Domains;

/// <summary>
/// A Modbus Device 
/// </summary>
public class Device
{
    /// <summary>
    /// the uuid of the device
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// the TCP/IP address it is connected to
    /// </summary>
    public string IpAddress { get; set; }

    /// <summary>
    /// the Name of the device
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// the TCP/IP port associated with the IP address
    /// </summary>
    public int PortNumber { get; set; }

    /// <summary>
    /// the current state of the device
    /// </summary>
    public DeviceState state { get; set; }

    /// <summary>
    /// the current state of the device
    /// </summary>
    public string Configuration { get; set; }

    /// <summary>
    /// Default constructor
    /// </summary>
    public Device()
    {
        Id = string.Empty;
        Name = string.Empty;
        IpAddress = string.Empty;
        PortNumber = 0;
        state = DeviceState.Draft;
        Configuration = string.Empty;
    }

    /// <summary>
    /// Creation constructor
    /// </summary>
    public Device(string _id, string _name, string _ipAddress, int _portNumber, DeviceState _state, string _configuration)
    {
        Id = _id;
        Name = _name;
        IpAddress = _ipAddress;
        PortNumber = _portNumber;
        state = _state;
        Configuration = _configuration;
    }
}
