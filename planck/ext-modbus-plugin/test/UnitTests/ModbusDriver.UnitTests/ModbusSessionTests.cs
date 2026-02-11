using System;
using System.IO;

using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

public class ModbusSessionTests
{
        [Fact]
        public void CreationNullParameters()
        {
            Assert.Throws<ArgumentNullException>(() => new ModbusSession(null, "", null));
        }

        [Fact]
        public void EmptyCreation()
        {
            var config = new ModbusConfig();
            var tstObj = new ModbusSession(config, "drivername", null);

            Assert.NotNull(tstObj.GetModbusConf());
            Assert.Empty(tstObj.GetAllEquipments());
        }        
}
