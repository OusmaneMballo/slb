using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

public class ModbusDriverUtilityTests
{
    [Fact]
    public void PackByteToregister_BadNumber()
    {
        Assert.Null(ModbusDriverUtility.PackByteToregister(new byte[] { 1 }));  // too small
        Assert.Null(ModbusDriverUtility.PackByteToregister(new byte[] { 1, 2, 3 }));  // weird size
        Assert.Null(ModbusDriverUtility.PackByteToregister(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 })); //too big
    }

    [Fact]
    public void PackByteToregister_2Bytes()
    {
        var result = ModbusDriverUtility.PackByteToregister(new byte[] { 1, 1 });
        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal((ushort)0x101, result[0]);
    }

    [Fact]
    public void PackByteToregister_4Bytes()
    {
        var result = ModbusDriverUtility.PackByteToregister(new byte[] { 1, 2, 1, 3 });
        Assert.NotNull(result);
        Assert.Equal(2, result.Length);
        Assert.Equal((ushort)0x102, result[0]);
        Assert.Equal((ushort)0x103, result[1]);
    }

    [Fact]
    public void PackByteToregister_8Bytes()
    {
        var result = ModbusDriverUtility.PackByteToregister(new byte[] { 1, 2, 1, 3, 1, 4, 1, 5 });
        Assert.NotNull(result);
        Assert.Equal(4, result.Length);
        Assert.Equal((ushort)0x102, result[0]);
        Assert.Equal((ushort)0x103, result[1]);
        Assert.Equal((ushort)0x104, result[2]);
        Assert.Equal((ushort)0x105, result[3]);
    }
}
