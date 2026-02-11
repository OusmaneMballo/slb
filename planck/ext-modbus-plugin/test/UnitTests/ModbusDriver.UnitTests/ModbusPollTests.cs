using System;
using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

public class ModbusPollTests
{
    [Fact]
    public void CreationNullParameters()
    {
        Assert.Throws<ArgumentNullException>(() => new ModbusPoll(null, null, false));
    }
}
