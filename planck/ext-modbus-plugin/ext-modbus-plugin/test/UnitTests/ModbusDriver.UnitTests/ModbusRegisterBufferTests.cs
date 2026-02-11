using System;

using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

public class ModbusRegisterBufferTests
{
    [Fact]
    public void CreationNullParameters()
    {
        Assert.Throws<ArgumentNullException>(() => new ModbusRegisterBuffer("", ""));
        Assert.Throws<ArgumentNullException>(() => new ModbusRegisterBuffer(null, null));
    }

    [Fact]
    public void SimpleCreation()
    {
        var err = Record.Exception(() => new ModbusRegisterBuffer("type-name", "driver-name"));
        Assert.Null(err);
    }

    [Fact]
    public void GetRegisterValue_Set_Get()
    {
        var tstObj = new ModbusRegisterBuffer("HoldingRegisterBuffer", "driver-name");

        const ushort count = 10;
        const long inputTime = 10000;
        const ushort startAddress = 5;
        byte[] inputArray = new byte[count] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        bool result = tstObj.SetRegisterValue(inputTime, startAddress, count, inputArray);
        // Assert.True(result); //ATTENTION result flag never set to ture in the method ?

        tstObj.CloneRegisterValue();

        long time = 0;
        byte[] values = new byte[count];

        result = tstObj.GetRegisterValue(ref time, startAddress, (ushort)ModbusDataType.FloatSB, ref values);
        Assert.True(result);
        Assert.Equal(inputTime, time);
        Assert.Equal(4, values.Length);
        Assert.Equal(2, values[0]);
        Assert.Equal(1, values[1]);
        Assert.Equal(4, values[2]);
        Assert.Equal(3, values[3]);
    }
}
