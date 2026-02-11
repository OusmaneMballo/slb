using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Messages.Objects;
using Slb.Planck.Modbus.ModbusDriver;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class ConfigurationCheckerHelperTests
{
    [Fact]
    public void CheckEquipmentEmptyName()
    {
        ModbusEquipment equipment = new ModbusEquipment() { Name = string.Empty };
        var errors = new List<string>();
        ConfigurationCheckerHelper.CheckEquipment(equipment, ref errors);
        Assert.NotEmpty(errors);
    }

    [Fact]
    public void CheckEquipmentBadPoolRate()
    {
        ModbusEquipment equipment = new ModbusEquipment()
        {
            Name = "equipment",
            PollRate = 100
        };
        var errors = new List<string>();
        ConfigurationCheckerHelper.CheckEquipment(equipment, ref errors);
        Assert.NotEmpty(errors);
    }

    [Fact]
    public void CheckEquipmentBadServerId()
    {
        ModbusEquipment equipment = new ModbusEquipment()
        {
            Name = "equipment",
            PollRate = 250,
            ServerId = 256
        };
        var errors = new List<string>();
        ConfigurationCheckerHelper.CheckEquipment(equipment, ref errors);
        Assert.NotEmpty(errors);
    }

    [Fact]
    public void CheckEquipmentOK()
    {
        ModbusEquipment equipment = new ModbusEquipment()
        {
            Name = "equipment",
            PollRate = 250,
            ServerId = 1
        };
        var errors = new List<string>();
        ConfigurationCheckerHelper.CheckEquipment(equipment, ref errors);
        Assert.Empty(errors);
    }

    [Fact]
    public void CheckChannelsBadName()
    {
        var channels = new List<ModbusChannel>()
        {
            new ModbusChannel() { ChannelName = "channel1" },
            new ModbusChannel() { ChannelName = "" }
        };
        var errors = new List<string>();
        ConfigurationCheckerHelper.CheckChannels("toto", channels, ref errors);
        Assert.NotEmpty(errors);
    }

    [Fact]
    public void CheckChannelsOK()
    {
        var channels = new List<ModbusChannel>()
        {
            new ModbusChannel() { ChannelName = "channel1" },
            new ModbusChannel() { ChannelName = "channel2" }
        };
        var errors = new List<string>();
        ConfigurationCheckerHelper.CheckChannels("toto", channels, ref errors);
        Assert.Empty(errors);
    }

    [Fact]
    public void IdenticalAddressesFound_True()
    {
        var channels = new List<ModbusChannel>()
        {
            new ModbusChannel() { Address=0, DataType= DataType.Int16SB},
            new ModbusChannel() { Address=1, DataType=  DataType.Int16SB},
            new ModbusChannel() { Address=0, DataType=  DataType.Int16SB},
        };

        var errors = new List<string>();
        Assert.True(ConfigurationCheckerHelper.IdenticalAddressesFound("my-equipment", channels, ref errors));
    }

    [Fact]
    public void IdenticalAddressesFound_False()
    {
        var channels = new List<ModbusChannel>()
        {
            new ModbusChannel() { Address=0, DataType=  DataType.Int16SB},
            new ModbusChannel() { Address=1, DataType=  DataType.Int16SB},
            new ModbusChannel() { Address=3, DataType=  DataType.Int16SB},
        };

        var errors = new List<string>();
        Assert.False(ConfigurationCheckerHelper.IdenticalAddressesFound("my-equipment", channels, ref errors));
    }

    [Fact]
    public void DecreasingAddressesFound_False()
    {
        var channels = new List<ModbusChannel>()
        {
            new ModbusChannel() { Address=0, DataType=  DataType.Int16SB},
            new ModbusChannel() { Address=1, DataType=  DataType.Int16SB},
            new ModbusChannel() { Address=3, DataType=  DataType.Int16SB},
        };

        var errors = new List<string>();
        Assert.False(ConfigurationCheckerHelper.DecreasingAddressesFound("my-equipment", channels, ref errors));
    }

    [Fact]
    public void DecreasingAddressesFound_True()
    {
        var channels = new List<ModbusChannel>()
        {
            new ModbusChannel() { Address=1, DataType=  DataType.Int16SB},
            new ModbusChannel() { Address=0, DataType=  DataType.Int16SB},
            new ModbusChannel() { Address=3, DataType=  DataType.Int16SB},
        };

        var errors = new List<string>();
        Assert.True(ConfigurationCheckerHelper.DecreasingAddressesFound("my-equipment", channels, ref errors));
    }

    [Fact]
    public void CheckChannelsList_SameAddress()
    {
        var channels = new List<ModbusChannel>()
        {
            new ModbusChannel() { Address=0, DataType=  DataType.Int16SB},
            new ModbusChannel() { Address=1, DataType=  DataType.Int16SB},
            new ModbusChannel() { Address=0, DataType=  DataType.Int16SB},
        };

        var errors = new List<string>();
        ConfigurationCheckerHelper.CheckAdressesList("my-equipment", channels, ref errors);

        Assert.NotEmpty(errors);
    }

    [Fact]
    public void CheckAddressesCollisions_Good()
    {
        var channels = new List<ModbusChannel>()
        {
            new ModbusChannel() { Address=0, DataType= DataType.Int16SB},
            new ModbusChannel() { Address=1, DataType= DataType.Float},
            new ModbusChannel() { Address=3, DataType= DataType.Int16SB},
            new ModbusChannel() { Address=4, DataType= DataType.Int64},
            new ModbusChannel() { Address=8, DataType= DataType.UInt16},
        };

        var errors = new List<string>();
        ConfigurationCheckerHelper.CheckAddressesCollisions("my-equipment", channels, ref errors);

        Assert.Empty(errors);
    }
}
