using Slb.Planck.Core.Logging.Abstractions;

using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class ConfigurationCheckerTests
{
    private ConfigurationChecker _configurationChecker;

    public ConfigurationCheckerTests()
    {
        _configurationChecker = new ConfigurationChecker(
            NullLogger.Instance);
    }

    [Fact]
    public void NullParameter()
    {
        var result = _configurationChecker.Check(null);
        Assert.Single(result);
    }

    [Fact]
    public void EmptyConfig()
    {
        var config = new ModbusConfig();
        var result = _configurationChecker.Check(config);
        Assert.NotEmpty(result);

        config.Equipments = new List<ModbusEquipment>();
        result = _configurationChecker.Check(config);
        Assert.NotEmpty(result);
    }

    [Fact]
    public void BadPoolRate()
    {
        var config = new ModbusConfig();
        config.Equipments = new List<ModbusEquipment>
        {
            new ModbusEquipment
            {
                Name = "Test",
                PollRate = 100
            }
        };
        var result = _configurationChecker.Check(config);
        Assert.NotEmpty(result);
    }
}
