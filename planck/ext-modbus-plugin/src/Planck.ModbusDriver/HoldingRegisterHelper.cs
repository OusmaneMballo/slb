using System;

namespace Slb.Planck.Modbus.ModbusDriver;

public static class HoldingRegisterHelper
{
    public static bool GetInt16DataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        if (element.Channeldatatype == ChannelDataType.Tag)
        {
            long timeMilliSinceEpoch = 0;
            byte[] byteArray = new byte[2];
            if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
            {
                byte tmp = byteArray[0];
                byteArray[0] = byteArray[1];
                byteArray[1] = tmp;

                var value = BitConverter.ToInt16(byteArray, 0);
                modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
                modbusDataPoint.ReadDataValue = value;
                return true;
            }
        }
        return false;
    }

    public static bool GetInt16SBDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        if (element.Channeldatatype == ChannelDataType.Tag)
        {
            long timeMilliSinceEpoch = 0;
            byte[] byteArray = new byte[2];
            if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
            {

                var value = BitConverter.ToInt16(byteArray, 0);
                modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
                modbusDataPoint.ReadDataValue = value;
                return true;
            }
        }
        return false;
    }

    public static bool GetUInt16DataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[2];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            byte tmp = byteArray[0];
            byteArray[0] = byteArray[1];
            byteArray[1] = tmp;
            var value = BitConverter.ToUInt16(byteArray, 0);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetUInt16SBDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[2];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = BitConverter.ToUInt16(byteArray, 0);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetInt32DataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[4];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetInt32FromBigToLittleEndian(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetInt32SWDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[4];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetInt32FromBigToLittleEndianSW(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetInt32SBDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[4];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetInt32FromBigToLittleEndianSB(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetUInt32DataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[4];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetUInt32FromBigToLittleEndian(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetUInt32SWDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[4];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetUInt32FromBigToLittleEndianSW(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetUInt32SBDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[4];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetUInt32FromBigToLittleEndianSB(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetInt64DataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[8];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetLongFromBigToLittleEndian(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetUInt64DataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[8];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetULongFromBigToLittleEndian(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetFloatDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[4];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetFloatFromBigToLittleEndian(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }


    public static bool GetFloatSWDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[4];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetFloatFromBigToLittleEndianSW(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetFloatSBDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[4];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetFloatFromBigToLittleEndianSB(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }

    public static bool GetDoubleDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        long timeMilliSinceEpoch = 0;
        byte[] byteArray = new byte[8];
        if (session.GetholdingRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, element.StartAddress, (ushort)element.Modbusdatatype, ref byteArray))
        {
            var value = ModbusDriverUtility.GetDoubleFromBigToLittleEndian(byteArray);
            modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
            modbusDataPoint.ReadDataValue = value;
            return true;
        }
        return false;
    }
}
