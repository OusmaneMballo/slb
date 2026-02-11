using System;

using Xunit;

using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests
{
    [Collection("Modbus.UnitTest.Collection")]
    public class HoldingRegisterHelperTests
    {
        private readonly ModbusSession _session;
        private Channel _channel;

        private const byte byte1 = 1; //= 0000 0001 = 0x01
        private const byte byte2 = 2; //= 0000 0010 = 0x02
        private const byte byte3 = 3; //= 0000 0011 = 0x03
        private const byte byte4 = 4; //= 0000 0100 = 0x04

        public HoldingRegisterHelperTests()
        {
            const ushort startAddress = 0;

            _channel = new Channel("1234", "driver-name");
            _channel.StartAddress = startAddress;
            _channel.Channeldatatype = ChannelDataType.Tag;

            _session = new ModbusSession(new ModbusConfig(), "driver-name", NullLogger.Instance);

            // write 4 bytes in the array
            _session.GetholdingRegisterBuffer().SetRegisterValue(1, startAddress, 4, new byte[] { byte1, byte2, byte3, byte4 });
            _session.GetholdingRegisterBuffer().CloneRegisterValue();
        }

        [Fact]
        public void GetInt16DataPoint()
        {
            _channel.Modbusdatatype = ModbusDataType.Int16;

            ModbusDataPoint dataPoint = new();
            Assert.True(HoldingRegisterHelper.GetInt16DataPoint(_session, _channel, ref dataPoint));

            var expected = BitConverter.ToInt16(new byte[] { byte2, byte1 });
            var value = (short)dataPoint.ReadDataValue;
            Assert.Equal(expected, value);
        }

        [Fact]
        public void GetInt16SBDataPoint()
        {
            _channel.Modbusdatatype = ModbusDataType.Int16SB;

            ModbusDataPoint dataPoint = new();
            Assert.True(HoldingRegisterHelper.GetInt16SBDataPoint(_session, _channel, ref dataPoint));

            var expected = BitConverter.ToInt16(new byte[] { byte1, byte2 });
            var value = (short)dataPoint.ReadDataValue;
            Assert.Equal(expected, value);
        }

        [Fact]
        public void GetInt32DataPoint()
        {
            _channel.Modbusdatatype = ModbusDataType.Int32;

            ModbusDataPoint dataPoint = new();
            Assert.True(HoldingRegisterHelper.GetInt32DataPoint(_session, _channel, ref dataPoint));

            var expected = ModbusDriverUtility.GetInt32FromBigToLittleEndian(new byte[] { byte2, byte1, byte4, byte3 });
            var value = (Int32)dataPoint.ReadDataValue;
            Assert.Equal(expected, value);
        }

        [Fact]
        public void GetFloatDataPoint()
        {
            _channel.Modbusdatatype = ModbusDataType.Float;

            ModbusDataPoint dataPoint = new();
            Assert.True(HoldingRegisterHelper.GetFloatDataPoint(_session, _channel, ref dataPoint));

            var expected = ModbusDriverUtility.GetFloatFromBigToLittleEndian(new byte[] { byte2, byte1, byte4, byte3 });
            var value = (float)dataPoint.ReadDataValue;
            Assert.Equal(expected, value);
        }
    }
}
