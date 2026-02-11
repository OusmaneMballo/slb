
using Xunit;

namespace Slb.Planck.Modbus.ModbusDriver.UnitTests;

public class ModbusDataTypeConverterTests
{
    [Fact]
    public void KnownValues()
    {
        Assert.Equal(ModbusDataType.Coil, ModbusDataTypeConverter.GetDataType("COIL"));
        Assert.Equal(ModbusDataType.Int16, ModbusDataTypeConverter.GetDataType("INT16"));
        Assert.Equal(ModbusDataType.Int16SB, ModbusDataTypeConverter.GetDataType("INT16SB"));
        Assert.Equal(ModbusDataType.UInt16, ModbusDataTypeConverter.GetDataType("UINT16"));
        Assert.Equal(ModbusDataType.UInt16SB, ModbusDataTypeConverter.GetDataType("UINT16SB"));
        Assert.Equal(ModbusDataType.UInt32, ModbusDataTypeConverter.GetDataType("UINT32"));
        Assert.Equal(ModbusDataType.UInt32SB, ModbusDataTypeConverter.GetDataType("UINT32SB"));
        Assert.Equal(ModbusDataType.UInt32SW, ModbusDataTypeConverter.GetDataType("UINT32SW"));
        Assert.Equal(ModbusDataType.Int32, ModbusDataTypeConverter.GetDataType("INT32"));
        Assert.Equal(ModbusDataType.Int32SB, ModbusDataTypeConverter.GetDataType("INT32SB"));
        Assert.Equal(ModbusDataType.Int32SW, ModbusDataTypeConverter.GetDataType("INT32SW"));
        Assert.Equal(ModbusDataType.Float, ModbusDataTypeConverter.GetDataType("FLOAT"));
        Assert.Equal(ModbusDataType.FloatSB, ModbusDataTypeConverter.GetDataType("FLOATSB"));
        Assert.Equal(ModbusDataType.FloatSW, ModbusDataTypeConverter.GetDataType("FLOATSW"));
        Assert.Equal(ModbusDataType.Double, ModbusDataTypeConverter.GetDataType("DOUBLE"));
        Assert.Equal(ModbusDataType.Int64, ModbusDataTypeConverter.GetDataType("INT64"));
        Assert.Equal(ModbusDataType.UInt64, ModbusDataTypeConverter.GetDataType("UINT64"));
    }
    [Fact]
    public void UnknownValues()
    {
        Assert.Equal(ModbusDataType.Undefined, ModbusDataTypeConverter.GetDataType(null));
        Assert.Equal(ModbusDataType.Undefined, ModbusDataTypeConverter.GetDataType(""));
        Assert.Equal(ModbusDataType.Undefined, ModbusDataTypeConverter.GetDataType("hello"));
    }
}
