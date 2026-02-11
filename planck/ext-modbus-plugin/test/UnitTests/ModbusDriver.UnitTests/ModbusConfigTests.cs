using System.IO;

using Xunit;

using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

[Collection("Modbus.UnitTest.Collection")]
public class ModbusConfigTests
{
    [Fact]
    public void EmptyCreation()
    {
        var config = new ModbusConfig();

        Assert.Equal(502, config.TcpIpPort);
        Assert.Equal("127.0.0.1", config.IpAddress);
        Assert.Empty(config.Equipments);
        Assert.Empty(config.PollSetConfig);
    }

    [Fact]
    public void Clear()
    {
        var xmlConfig = File.ReadAllText("Data\\SimpleSample.xml");
        var config = ModbusConfigFactory.CreateModbusConfig(xmlConfig, "drivername", NullLogger.Instance);

        Assert.NotEmpty(config.Equipments);
        Assert.NotEmpty(config.PollSetConfig);

        config.Clear();

        Assert.Empty(config.Equipments);
        Assert.Empty(config.PollSetConfig);
    }
}
