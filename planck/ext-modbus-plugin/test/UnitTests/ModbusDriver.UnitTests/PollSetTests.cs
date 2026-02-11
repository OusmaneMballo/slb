using System;
using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

[Collection("Modbus.UnitTest.Collection")]
public class PollSetTests
{
    private const string default_slave_id = "1";

    [Fact]
    public void CreationNullParameters()
    {
        Assert.Throws<ArgumentNullException>(() => new PollSet(null));
        Assert.Throws<ArgumentNullException>(() => new PollSet(""));
    }

    [Fact]
    public void Creation_Empty()
    {
        var tstObj = new PollSet("foo");

        tstObj.FinalizeAndValidate(new ModbusConfig());

        Assert.False(tstObj.PollValidated);

        Assert.Empty(tstObj.PollRateStr);
        Assert.Empty(tstObj.StartAddressStr);
        Assert.Empty(tstObj.LengthStr);
        Assert.Empty(tstObj.ModbusFunctionCodeStr);
        Assert.Empty(tstObj.PhaseStr);
        Assert.Empty(tstObj.UuidStr);
        Assert.Equal(default_slave_id, tstObj.SlaveIdStr);
    }

    [Fact]
    public void Good_Values()
    {
        var config = new ModbusConfig();
        var tstObj = new PollSet("foo");

        tstObj.PollRateStr = "1001";
        tstObj.StartAddressStr = "11";
        tstObj.LengthStr = "20";
        tstObj.ModbusFunctionCodeStr = "2";
        tstObj.PhaseStr = "3000";
        tstObj.UuidStr = "abcd";
        tstObj.SlaveIdStr = "42";


        tstObj.FinalizeAndValidate(config);

        Assert.True(tstObj.PollValidated);

        Assert.Equal(1001, tstObj.PollRate);
        Assert.Equal(11, tstObj.StartAddress);
        Assert.Equal(20, tstObj.Length);
        Assert.Equal(2, tstObj.ModbusFunctionCode);
        Assert.Equal(3000, tstObj.Phase);
        Assert.Equal(42, tstObj.SlaveId);
    }

    [Fact]
    public void Default_PoolRate()
    {
        var config = new ModbusConfig();

        config.PollFrequency = 20000; // milli seconds

        var tstObj = new PollSet("foo");

        tstObj.PollRateStr = "stupid-value";
        tstObj.FinalizeAndValidate(config);

        Assert.Equal(20000, tstObj.PollRate);
    }

    [Fact]
    public void Default_Phase()
    {
        var config = new ModbusConfig();
        config.Phase = 1100;

        var tstObj = new PollSet("foo");
        tstObj.PhaseStr = string.Empty;
        tstObj.FinalizeAndValidate(config);
        Assert.Equal(1100, tstObj.Phase);
    }
}
