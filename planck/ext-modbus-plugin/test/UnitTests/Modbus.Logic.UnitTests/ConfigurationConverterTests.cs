using System;

using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class ConfigurationConverterTests
{
    private ConfigurationConverter _configurationConverter;

    public ConfigurationConverterTests()
    {
        _configurationConverter = new ConfigurationConverter(
            NullLogger.Instance);
    }

    [Fact]
    public void EmptyParameter()
    {
        Assert.Empty(_configurationConverter.ConvertToXml(null));
    }

    [Fact]
    public void EmptyConfig()
    {
        var config = new ModbusConfig();
        Assert.Throws<NullReferenceException>(() => _configurationConverter.ConvertToXml(config));
    }

    [Fact]
    public void GetFunction()
    {
        Assert.Equal("COIL", ConfigurationConverter.GetFunction(FunctionCode.Coil));
        Assert.Equal("INPUT", ConfigurationConverter.GetFunction(FunctionCode.Input));
        Assert.Equal("HOLDING", ConfigurationConverter.GetFunction(FunctionCode.Holding));
        Assert.Equal("DISCRETE", ConfigurationConverter.GetFunction(FunctionCode.Discrete));
    }

    [Fact]
    public void GetDataType()
    {
        Assert.Equal("Int16SB", ConfigurationConverter.GetDataType(DataType.Int16SB));
        Assert.Equal("Float", ConfigurationConverter.GetDataType(DataType.Float));
        Assert.Equal("Int32", ConfigurationConverter.GetDataType(DataType.Int32));
    }

    [Fact]
    public void GetEquipmentMapLength_Empty()
    {
        Assert.Equal(0, ConfigurationConverter.GetEquipmentMapLength(new List<ModbusChannel>()));
    }

    [Fact]
    public void GetEquipmentMapLength_OneChannel()
    {
        var channels = new List<ModbusChannel>
        {
            new ModbusChannel
            {
                Address = 1,
                DataType = DataType.UInt32
            }
        };
        Assert.Equal(2, ConfigurationConverter.GetEquipmentMapLength(channels));
    }

    [Fact]
    public void GetEquipmentMapLength_Simple()
    {
        var channels = new List<ModbusChannel>
        {
            new ModbusChannel
            {
                Address = 1,
                DataType = DataType.Int16
            },
            new ModbusChannel
            {
                Address = 2,
                DataType = DataType.FloatSB
            },
            new ModbusChannel
            {
                Address = 4,
                DataType = DataType.Double
            }
        };
        Assert.Equal(7, ConfigurationConverter.GetEquipmentMapLength(channels));
    }

    [Fact]
    public void GetEquipmentMapLength_WithHole()
    {
        var channels = new List<ModbusChannel>
        {
            new ModbusChannel
            {
                Address = 1,
                DataType = DataType.Int16
            },
            new ModbusChannel
            {
                Address = 2,
                DataType = DataType.FloatSB
            },
            new ModbusChannel
            {
                Address = 5,
                DataType = DataType.Int16
            }
        };
        Assert.Equal(5, ConfigurationConverter.GetEquipmentMapLength(channels));
    }
}
