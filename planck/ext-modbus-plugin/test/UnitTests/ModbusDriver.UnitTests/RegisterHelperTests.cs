using System;

using Xunit;

using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

[Collection("Modbus.UnitTest.Collection")]
public class RegisterHelperTests
{
    private const byte byte1 = 1; //= 0000 0001 = 0x01
    private const long refTime = 10000042;
    private const ushort startAddress = 0;

    private readonly ModbusSession _session;
    private Channel _channel;

    public RegisterHelperTests()
    {
        _channel = new Channel("1234", "driver-name");
        _channel.StartAddress = startAddress;
        _channel.Channeldatatype = ChannelDataType.Tag;
        _channel.Modbusdatatype = ModbusDataType.Coil;

        _session = new ModbusSession(new ModbusConfig(), "driver-name", NullLogger.Instance);

    }

    [Fact]
    public void GetCoilRegisterDataPoint()
    {
        _session.GetcoilRegisterBuffer().SetRegisterValue(refTime, startAddress, 2, new byte[] { byte1, byte1 });
        _session.GetcoilRegisterBuffer().CloneRegisterValue();

        ModbusDataPoint dataPoint = new();
        Assert.True(RegisterHelper.GetCoilRegisterDataPoint(_session, _channel, ref dataPoint));

        var expected = BitConverter.ToBoolean(new byte[] { byte1 });
        var value = (bool)dataPoint.ReadDataValue;
        Assert.Equal(expected, value);
        Assert.Equal(refTime, dataPoint.MilliSinceEpoch);
    }

    [Fact]
    public void GetDiscreteInputRegisterDataPoint()
    {
        _session.GetdiscreteinputRegisterBuffer().SetRegisterValue(refTime, startAddress, 2, new byte[] { byte1, byte1 });
        _session.GetdiscreteinputRegisterBuffer().CloneRegisterValue();

        ModbusDataPoint dataPoint = new();
        Assert.True(RegisterHelper.GetDiscreteInputRegisterDataPoint(_session, _channel, ref dataPoint));

        var expected = BitConverter.ToBoolean(new byte[] { byte1 });
        var value = (bool)dataPoint.ReadDataValue;
        Assert.Equal(expected, value);
        Assert.Equal(refTime, dataPoint.MilliSinceEpoch);
    }
    
}
