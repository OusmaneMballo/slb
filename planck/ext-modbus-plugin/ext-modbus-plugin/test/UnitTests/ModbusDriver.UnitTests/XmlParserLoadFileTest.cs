using System.IO;

using Xunit;

using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

public class XmlParserLoadFileTest
{
    private string _xmlConfig;

    public XmlParserLoadFileTest()
    {
        _xmlConfig = File.ReadAllText("Data\\SimpleSample.xml");
    }

    [Fact]
    public void CheckFileSyntax()
    {
        ModbusMapXmlParser parser = new ModbusMapXmlParser(_xmlConfig, "MyDriver", NullLogger.Instance);
        Assert.True(parser.XmlFileLoadandValidate());
    }

    [Fact]
    public void CheckLoadedSession()
    {
        var parser = new ModbusMapXmlParser(_xmlConfig, "MyDriver", NullLogger.Instance);
        var config = new ModbusConfig();

        Assert.True(parser.XmlFileLoadandValidate());
        Assert.True(parser.SessionSettingsBuild(config));

        Assert.Single(config.PollSetConfig);
        var pollSet = config.PollSetConfig[0];

        Assert.Equal("1", pollSet.StartAddressStr);
        Assert.Equal(1, pollSet.StartAddress);

        Assert.Equal("500", pollSet.LengthStr);
        Assert.Equal(500, pollSet.Length);

        Assert.Equal("1", pollSet.ModbusFunctionCodeStr);
        Assert.Equal(1, pollSet.ModbusFunctionCode);

        Assert.Equal("0", pollSet.PhaseStr);
        Assert.Equal(100, pollSet.Phase);

        Assert.Equal("2000", pollSet.PollRateStr);
        Assert.Equal(2000, pollSet.PollRate);

        Assert.Equal("42", pollSet.SlaveIdStr);
        Assert.Equal(42, pollSet.SlaveId);

        Assert.Single(config.Equipments);
        var equipment = config.Equipments[0];

        Assert.Equal("SEPL-E", equipment.EquipmentName);
        Assert.Equal("2.3", equipment.Version);
        Assert.Equal("1000", equipment.SerialNumber);
        Assert.Equal("no", equipment.Status);

        Assert.Single(equipment.GetAllChannels());
        var channel = equipment.GetAllChannels()[0];
        Assert.Equal("Discrete_Input_1", channel.ChannelName);
        Assert.Equal("Coil", channel.ModbusDataTypeStr);

        Assert.Equal("10", channel.StartAddressStr);
        Assert.Equal(10, channel.StartAddress);
    }
}
