using System.Collections.Generic;
using System.IO;
using System.Linq;

using Xunit;
using Xunit.Sdk;

using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

[Collection("Modbus.UnitTest.Collection")]
public class ModbusMapXmlParserTest
{
    [Fact]
    public void XmlFileLoadandValidate_1()
    {
        var content = File.ReadAllText("Data\\ModbusSample.xml");
        ModbusMapXmlParser parser = new ModbusMapXmlParser(content, "MyDriver", NullLogger.Instance);
        Assert.True(parser.XmlFileLoadandValidate());
    }

    [Fact]
    public void XmlFileLoadandValidate_2()
    {
        var content = File.ReadAllText("Data\\ModbusSample_three_polls.xml");
        ModbusMapXmlParser parser = new ModbusMapXmlParser(content, "MyDriver", NullLogger.Instance);
        Assert.True(parser.XmlFileLoadandValidate());
    }

    [Fact]
    public void SessionTwoEquipmentsTwoChannels()
    {
        var content = File.ReadAllText("Data\\ModbusSample.xml");
        ModbusMapXmlParser parser = new ModbusMapXmlParser(content, "MyDriver", NullLogger.Instance);

        var config= new ModbusConfig();
        Assert.True(parser.XmlFileLoadandValidate());
        Assert.True(parser.SessionSettingsBuild(config));

        Assert.Equal(2, config.Equipments.Count);
        Assert.Equal(2, config.Equipments[0].GetAllChannels().Count);
    }

    [Fact]
    public void CheckChannelScaling()
    {
        var content = File.ReadAllText("Data\\ModbusSample.xml");
        ModbusMapXmlParser parser = new ModbusMapXmlParser(content, "MyDriver", NullLogger.Instance);

        var config = new ModbusConfig();
        Assert.True(parser.XmlFileLoadandValidate());
        Assert.True(parser.SessionSettingsBuild(config));

        Assert.Equal("YES", config.Equipments[1].GetAllChannels()[0].ScalingAvailable);
        Assert.Equal(42, config.Equipments[1].GetAllChannels()[0].GetRange().LowerRange);
        Assert.Equal(420, config.Equipments[1].GetAllChannels()[0].GetRange().UpperRange);
        Assert.Equal(100, config.Equipments[1].GetAllChannels()[0].GetScaling().CurrentMin);
        Assert.Equal(500, config.Equipments[1].GetAllChannels()[0].GetScaling().CurrentMax);
        Assert.Equal(200, config.Equipments[1].GetAllChannels()[0].GetScaling().ProcessMin);
        Assert.Equal(600, config.Equipments[1].GetAllChannels()[0].GetScaling().ProcessMax);
    }

    [Fact]
    public void SessionThreePolls()
    {
        var content = File.ReadAllText("Data\\ModbusSample_three_polls.xml");
        ModbusMapXmlParser parser = new ModbusMapXmlParser(content, "MyDriver", NullLogger.Instance);

        var config = new ModbusConfig();
        Assert.True(parser.XmlFileLoadandValidate());
        Assert.True(parser.SessionSettingsBuild(config));

        Assert.Equal(3, config.Equipments.Count);
        Assert.Equal(3, config.PollSetConfig.Count);
    }

    [Fact]
    public void CheckGenerateUniqueID()
    {
        ModbusMapXmlParser parser = new ModbusMapXmlParser(string.Empty, "MyDriver", NullLogger.Instance);

        int size = 1000;
        List<string> uuid = new List<string>(size);

        for (int i = 0; i < size; i++)
        {
            uuid.Add(XmlParserHelper.GenerateUniqueID());
        }

        List<string> duplicateKeys = uuid.GroupBy(x => x)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key).ToList();

        if (duplicateKeys.Count > 0)
        {
            throw new XunitException("CheckUniqueID: key duplication");
        }
    }
}

