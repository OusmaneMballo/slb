namespace Slb.Planck.Modbus.Messages.Objects;

/// <summary>
/// Representation of a Modbus Channel within and ModbusEquipment
/// </summary>
public class ModbusChannel
{
    /// <summary>
    /// type of modbus data
    /// </summary>
    public DataType DataType { get; set; }

    /// <summary>
    /// register address in the modbus map
    /// </summary>
    public ushort Address { get; set; }

    /// <summary>
    /// the drillops channel name for data storage
    /// </summary>
    public string ChannelName { get; set; }

    /// <summary>
    /// unit associated wit the data read
    /// </summary>
    public string Unit { get; set; }
}
