namespace Slb.Planck.Modbus.Messages.Objects;

/// <summary>
/// The different modbus data supported
/// </summary>
public enum DataType
{
#pragma warning disable CS1591
    Undefined = 0,
    Coil,
    Int16,
    Int16SB,
    UInt16,
    UInt16SB,
    Int32,
    Int32SW,
    Int32SB,
    UInt32,
    UInt32SW,
    UInt32SB,
    Int64,
    UInt64,
    Float,
    FloatSW,
    FloatSB,
    Double
}

