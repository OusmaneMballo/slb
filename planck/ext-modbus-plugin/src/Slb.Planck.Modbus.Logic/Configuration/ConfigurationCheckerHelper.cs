
namespace Slb.Planck.Modbus.Logic.Configuration;

public static class ConfigurationCheckerHelper
{
    public static void CheckEquipment(ModbusEquipment equipment, ref List<string> errors)
    {
        if (string.IsNullOrWhiteSpace(equipment.Name))
        {
            errors.Add("an equipment name is not specified.");
        }

        if (equipment.PollRate < 250)
        {
            errors.Add($"The equipment '{equipment.Name}', must have a poll rate greater than 250ms.");
        }

        if (equipment.ServerId > 255)
        {
            errors.Add($"The equipment '{equipment.Name}', must have a server id in the range [0...255].");
        }
    }

    public static void CheckChannels(string equipmentName, IList<ModbusChannel> channels, ref List<string> errors)
    {
        foreach (var channel in channels)
        {
            if (channel == null)
            {
                errors.Add($"The equipment '{equipmentName}', has an empty channel.");
                return;
            }

            if (string.IsNullOrWhiteSpace(channel.ChannelName))
            {
                errors.Add($"The equipment '{equipmentName}', has a channel without name");
            }
        }
    }

    public static void CheckAdressesList(string equipmentName, IList<ModbusChannel> channels, ref List<string> errors)
    {
        if (IdenticalAddressesFound(equipmentName, channels, ref errors)) return;
        if (DecreasingAddressesFound(equipmentName, channels, ref errors)) return;

        // Here all adresses are unique and the right order so we can check for collisions
        CheckAddressesCollisions(equipmentName, channels, ref errors);
    }

    public static bool DecreasingAddressesFound(string equipmentName, IList<ModbusChannel> channels, ref List<string> errors)
    {
        bool found = false;
        ushort previousAddress = 0;
        string previousName = string.Empty;
        foreach (var channel in channels)
        {
            if (channel.Address < previousAddress)
            {
                errors.Add($"Channel '{channel.ChannelName}' has a smaller address than '{previousName}' in equipment '{equipmentName}'");
                found = true;
            }
            previousAddress = channel.Address;
            previousName = channel.ChannelName;
        }
        return found;
    }

    public static bool IdenticalAddressesFound(string equipmentName, IList<ModbusChannel> channels, ref List<string> errors)
    {
        bool found = false;
        var addresses = new HashSet<ushort>();
        foreach (var channel in channels)
        {
            if (addresses.Contains(channel.Address))
            {
                errors.Add($"Address '{channel.Address}' is already used in equipment '{equipmentName}'");
                found = true;
            }
            addresses.Add(channel.Address);
        }
        return found;
    }

    public static void CheckAddressesCollisions(string equipmentName, IList<ModbusChannel> channels, ref List<string> errors)
    {
        ushort index = 0;
        ushort previousAddress = 0;
        ushort dataLength = 0;

        foreach (var channel in channels)
        {
            if (index == 0)
            {
                previousAddress = channel.Address;
                dataLength = GetDataLength(channel.DataType);
                index++;
                continue;
            }

            if (channel.Address < previousAddress + dataLength)
            {
                errors.Add($"Channel '{channel.ChannelName}' has a colliding address with previous channel in equipment '{equipmentName}'");
            }

            previousAddress = channel.Address;
            dataLength = GetDataLength(channel.DataType);
            index++;
        }
    }

    private static ushort GetDataLength(DataType dataType)
    {
        switch (dataType)
        {
            case DataType.Coil:
            case DataType.Int16:
            case DataType.Int16SB:
            case DataType.UInt16:
            case DataType.UInt16SB:
                return 1;
            case DataType.UInt32:
            case DataType.UInt32SW:
            case DataType.UInt32SB:
            case DataType.Int32:
            case DataType.Int32SW:
            case DataType.Int32SB:
            case DataType.Float:
            case DataType.FloatSW:
            case DataType.FloatSB:
                return 2;
            case DataType.Double:
            case DataType.Int64:
            case DataType.UInt64:
                return 4;
        }
        return 1;
    }
}
