using System;

using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

[Collection("Modbus.UnitTest.Collection")]
public class ScalingTests
{
        [Fact]
        public void Creation_Empty()
        {
            var tstObj = new Scaling("foo");

            tstObj.FinalizeAndValidate();

            Assert.False(tstObj.ScalingValidated);

            Assert.Empty(tstObj.ProcessMinStr);
            Assert.Empty(tstObj.ProcessMaxStr);
            Assert.Empty(tstObj.CurrentMinStr);
            Assert.Empty(tstObj.CurrentMaxStr);

            Assert.Equal(0, tstObj.ProcessMin);
            Assert.Equal(0, tstObj.ProcessMax);
            Assert.Equal(0, tstObj.CurrentMin);
            Assert.Equal(0, tstObj.CurrentMax);
        }

        [Fact]
        public void DriverNameMandatory()
        {
            Assert.Throws<ArgumentNullException>(() => new Scaling(null));
            Assert.Throws<ArgumentNullException>(() => new Scaling(string.Empty));
        }

        [Fact]
        public void Creation_Check_Good_Value()
        {
            var tstObj = new Scaling("foo");
            tstObj.CurrentMinStr = "1";
            tstObj.CurrentMaxStr = "10";
            tstObj.ProcessMinStr = "100";
            tstObj.ProcessMaxStr = "200";

            tstObj.FinalizeAndValidate();

            Assert.Equal(1, tstObj.CurrentMin);
            Assert.Equal(10, tstObj.CurrentMax);
            Assert.Equal(100, tstObj.ProcessMin);
            Assert.Equal(200, tstObj.ProcessMax);

            Assert.True(tstObj.ScalingValidated);
        }

        [Fact]
        public void Creation_Check_Bad_Value()
        {
            const string badNb = "not-really-a-number";
            const string tooSmall = "-99999999999999999999999999999999999999999999999999999999";
            const string tooBig = "99999999999999999999999999999999999999999999999999999999";
            var tstObj = new Scaling("foo");

            tstObj.ProcessMinStr = badNb;
            tstObj.ProcessMaxStr = tooSmall;
            tstObj.CurrentMinStr = badNb;
            tstObj.CurrentMaxStr = tooBig;

            tstObj.FinalizeAndValidate();

            Assert.Equal(0, tstObj.ProcessMin);
            Assert.Equal(float.NegativeInfinity, tstObj.ProcessMax);
            Assert.Equal(0, tstObj.CurrentMin);
            Assert.Equal(float.PositiveInfinity, tstObj.CurrentMax);

            Assert.False(tstObj.ScalingValidated);
        }
}
