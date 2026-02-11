using System;
using System.IO;

using Xunit;
using Moq;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

public class ModbusDriverTests
{
    [Fact]
    public void LoadConfiguration()
    {
        var xmlConfig = File.ReadAllText("Data\\SimpleSample.xml");
        var tstObj = new ModbusDriver("127.0.0.1", 502, "driver-name", null, false);

        var result = tstObj.LoadConfiguration(xmlConfig);
        Assert.True(result);
    }   

    [Fact]
    public void GetDatafromUuid_ShouldReturnModbusDataPointList()
    {
        string uuid = "your-uuid";

        //var modbusSessionMock = new Mock<ModbusSession>();
        var modbusDriver = new ModbusDriver("127.0.0.1", 502, "driver-name", null, false);

        var result = modbusDriver.GetDatafromUuid(uuid);

        Assert.NotNull(result);
        Assert.Empty(result);
    }
}
