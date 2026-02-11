using System.ComponentModel.DataAnnotations;

namespace Slb.Planck.Modbus.Messages;

/// <summary>
/// Request to init a modbus device
/// </summary>
public class CreateDeviceRequest
{
    /// <summary>
    /// Name of the device
    /// </summary>
    [Required]
    public string Name { get; set; }

    /// <summary>
    /// IP Address to connect to
    /// </summary>
    [Required]
    public string TcpIpAddress { get; set; }

    /// <summary>
    /// port number 
    /// </summary>
    [Required]
    public int Port { get; set; }
}