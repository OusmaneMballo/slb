using System.Collections.Generic;

namespace Slb.Planck.Modbus.Messages.Objects;

/// <summary>
/// an Equipment witih a ModbusConfig
/// </summary>
public class ModbusEquipment
{
    /// <summary>
    /// Friendly name of the equipment
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// Modbus Slave ID
    /// </summary>
    public ushort ServerId { get; set; }

    /// <summary>
    /// pool rate in milli seconds for all ModbusChannel
    /// </summary>
    public ushort PollRate { get; set; }
    
    /// <summary>
    /// modbus function for the read operation
    /// </summary>
    public FunctionCode FunctionCode { get; set; }
    
    /// <summary>
    /// list of channels for the read operation
    /// </summary>
    public List<ModbusChannel> Channels { get; set; }
}
