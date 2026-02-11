using System;

using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

[Collection("Modbus.UnitTest.Collection")]
public class ChannelTests
{
    const string UUID = "1234";
    const string CLIENT_NAME = "client-name";

    private readonly Channel _channel;

    public ChannelTests()
    {
        _channel = new Channel(UUID, CLIENT_NAME);
    }

    [Fact]
    public void EmptyCreation()
    {
        Assert.Equal(UUID, _channel.Uuid);

        _channel.FinalizeAndValidate();

        Assert.False(_channel.ChannelValidated);
    }

    [Fact]
    public void DriverNameMandatory()
    {
        Assert.Throws<ArgumentNullException>(() => new Channel(UUID, null));
        Assert.Throws<ArgumentNullException>(() => new Channel(UUID, ""));
    }

    [Fact]
    public void CreationBadStartAddress()
    {
        _channel.ChannelName = "channel-1";
        _channel.StartAddressStr = "not-a-value";

        _channel.FinalizeAndValidate();

        Assert.False(_channel.ChannelValidated);
        Assert.Equal(0, _channel.StartAddress);
    }

    [Fact]
    public void CreationGoodMinimal()
    {
        _channel.ChannelName = "channel-1";
        _channel.StartAddressStr = "42";

        _channel.FinalizeAndValidate();

        Assert.True(_channel.ChannelValidated);

        Assert.Equal(42, _channel.StartAddress);
        Assert.Equal("Unitless", _channel.AcquisitionUnit);
        Assert.Equal("Dimensionless", _channel.MeasurementType);
    }
}
