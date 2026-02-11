using System.Collections.Generic;

namespace Slb.Planck.Modbus.ModbusDriver;

public static class ModbusDataTypeConverter
{
    private static readonly Dictionary<string, ModbusDataType> _DataTypeMap = new Dictionary<string, ModbusDataType>
    {
        { "COIL", ModbusDataType.Coil },
        { "INT16", ModbusDataType.Int16 },
        { "INT16SB", ModbusDataType.Int16SB },
        { "UINT16", ModbusDataType.UInt16 },
        { "UINT16SB", ModbusDataType.UInt16SB },
        { "UINT32", ModbusDataType.UInt32 },
        { "UINT32SB", ModbusDataType.UInt32SB },
        { "UINT32SW", ModbusDataType.UInt32SW },
        { "INT32", ModbusDataType.Int32 },
        { "INT32SB", ModbusDataType.Int32SB },
        { "INT32SW", ModbusDataType.Int32SW },
        { "FLOAT", ModbusDataType.Float },
        { "FLOATSB", ModbusDataType.FloatSB },
        { "FLOATSW", ModbusDataType.FloatSW },
        { "DOUBLE", ModbusDataType.Double },
        { "INT64", ModbusDataType.Int64 },
        { "UINT64", ModbusDataType.UInt64 },
    };

    /// <summary>
    /// Get Data Type
    /// </summary>
    /// <param name="dataType">Data Type</param>
    /// <returns>ushort</returns>
    public static ModbusDataType GetDataType(string dataType)
    {
        if (!string.IsNullOrEmpty(dataType))
        {
            var cmpString = dataType.ToUpper().Trim();
            if (_DataTypeMap.TryGetValue(cmpString, out var mdbType))
            {
                return mdbType;
            }
        }

        return ModbusDataType.Undefined;
    }
}

