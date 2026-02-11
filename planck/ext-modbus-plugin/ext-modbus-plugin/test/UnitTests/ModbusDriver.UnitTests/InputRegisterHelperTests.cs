using Xunit;

using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

[Collection("Modbus.UnitTest.Collection")]
public class InputRegisterHelperTests
{
    private readonly ModbusSession _session;
    private Channel _channel;

    private const byte byte1 = 1; //= 0000 0001 = 0x01
    private const byte byte2 = 2; //= 0000 0010 = 0x02
    private const byte byte3 = 3; //= 0000 0011 = 0x03
    private const byte byte4 = 4; //= 0000 0100 = 0x04

    public InputRegisterHelperTests()
    {
        const ushort startAddress = 0;

        _channel = new Channel("1234", "driver-name");
        _channel.StartAddress = startAddress;
        _channel.Channeldatatype = ChannelDataType.Tag;

        _session = new ModbusSession(new ModbusConfig(), "driver-name", NullLogger.Instance);

        // write 4 bytes in the array
        _session.GetinputRegisterBuffer().SetRegisterValue(1, startAddress, 4, new byte[] { byte1, byte2, byte3, byte4 });
        _session.GetinputRegisterBuffer().CloneRegisterValue();
    }

    [Fact]
    public void GetFloatSBDataPoint()
    {
        _channel.Modbusdatatype = ModbusDataType.FloatSB;

        ModbusDataPoint dataPoint = new();
        Assert.True(InputRegisterHelper.GetFloatSBDataPoint(_session, _channel, ref dataPoint));

        var expected = ModbusDriverUtility.GetFloatFromBigToLittleEndianSB(new byte[] { byte2, byte1, byte4, byte3 });
        var value = (float)dataPoint.ReadDataValue;
        Assert.Equal(expected, value);
    }
}