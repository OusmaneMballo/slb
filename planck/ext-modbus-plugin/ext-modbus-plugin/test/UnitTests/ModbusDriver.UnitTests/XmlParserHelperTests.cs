using System.IO;

using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests
{
    public class XmlParserHelperTests
    {
        [Fact]
        public void GetRandom()
        {
            var id = XmlParserHelper.GetRandom(4);
            Assert.NotEmpty(id);
            Assert.Equal(4, id.Length);
        }

        [Fact]
        public void GenerateUniqueID()
        {
            var id = XmlParserHelper.GenerateUniqueID();
            Assert.NotNull(id);
            Assert.NotEmpty(id);
        }

        [Fact]
        public void IsValidFunctionRegister()
        {
            int code = 0;

            Assert.False(XmlParserHelper.IsValidFunctionRegister("foo", ref code));

            Assert.True(XmlParserHelper.IsValidFunctionRegister("holding", ref code));
            Assert.Equal(3, code);

            Assert.True(XmlParserHelper.IsValidFunctionRegister("input", ref code));
            Assert.Equal(4, code);

            Assert.True(XmlParserHelper.IsValidFunctionRegister("coil", ref code));
            Assert.Equal(1, code);

            Assert.True(XmlParserHelper.IsValidFunctionRegister("discrete", ref code));
            Assert.Equal(2, code);
        }
    }
}
