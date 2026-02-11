using System;

using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

[Collection("Modbus.UnitTest.Collection")]
public class RangeTests
{
        [Fact]
        public void Creation_Empty()
        {
            var tstObj = new Range("foo");

            tstObj.FinalizeAndValidate();

            Assert.False(tstObj.RangeValidated);

            Assert.Empty(tstObj.LowerRangeStr);
            Assert.Empty(tstObj.UpperRangeStr);
            Assert.Equal(0, tstObj.LowerRange);
            Assert.Equal(0, tstObj.UpperRange);
        }

        [Fact]
        public void DriverNameMandatory()
        {
            Assert.Throws<ArgumentNullException>(() => new Range(null));
            Assert.Throws<ArgumentNullException>(() => new Range(string.Empty));
        }

        [Fact]
        public void Good_Values()
        {
            var tstObj = new Range("foo");

            tstObj.LowerRangeStr = "10";
            tstObj.UpperRangeStr = "20";

            tstObj.FinalizeAndValidate();

            Assert.Equal(10, tstObj.LowerRange);
            Assert.Equal(20, tstObj.UpperRange);
            Assert.True(tstObj.RangeValidated);
        }

        [Fact]
        public void Bad_String_Format()
        {
            const string badNb = "not-really-a-number";
            var tstObj = new Range("foo");

            tstObj.LowerRangeStr = badNb;
            tstObj.UpperRangeStr = badNb;

            tstObj.FinalizeAndValidate();

            Assert.False(tstObj.RangeValidated);
            Assert.Equal(0, tstObj.LowerRange);
            Assert.Equal(0, tstObj.UpperRange);
        }
}
