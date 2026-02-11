using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

public class EquipmentTests
{
    [Fact]
    public void Creation()
    {
        Equipment tstObj = new Equipment();
        Assert.Empty(tstObj.GetAllChannels());
    }
}
