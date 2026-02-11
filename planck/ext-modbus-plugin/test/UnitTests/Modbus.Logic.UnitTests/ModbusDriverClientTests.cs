using System;

using Slb.Planck.Modbus.Logic.Connection;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class ModbusDriverClientTests
{
    [Fact]
    public void CreationBadParams()
    {
        Assert.Throws<ArgumentNullException>(() => new ModbusDriverClient(null, null, null, null));
    }
}
