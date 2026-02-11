using System.Collections.Generic;

namespace Slb.Planck.Modbus.Messages.Objects;

/// <summary>
/// Configuration for a Modbus device
/// </summary>
public class ModbusConfig
{
    /// <summary>
    /// version for storage and retrieval
    /// </summary>
    public string Version { get; }

    /// <summary>
    /// a list of Equipments
    /// </summary>
    public List<ModbusEquipment> Equipments { get; set; }

    /// <summary>
    /// default creation
    /// </summary>
    public ModbusConfig()
    {
        Version = "1";
    }
}
