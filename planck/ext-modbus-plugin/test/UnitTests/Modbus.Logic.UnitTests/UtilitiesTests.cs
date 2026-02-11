using System.Text;

using Slb.Planck.Modbus.Messages.Objects;
using Slb.Planck.Modbus.Logic.Utility;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class UtilitiesTests
{
    [Fact]
    public void GetConfigurationBuffer_BadConfig_ReturnNull()
    {
        Assert.Empty(Utilities.GetConfigurationBuffer(null));
    }

    [Fact]
    public void GetConfigurationBuffer_EmptyConfig_ReturnNull()
    {
        const string emptyConfig = "{\"Version\":\"1\",\"Equipments\":null}";
        var config = Utilities.GetConfigurationBuffer(new ModbusConfig());
        var configString = Encoding.UTF8.GetString(config);
        Assert.Equal(emptyConfig, configString);
    }
}
