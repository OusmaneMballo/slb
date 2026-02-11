using System;

namespace Slb.Planck.Modbus.ModbusDriver;

public static class RegisterHelper
{
    /// <summary>
    /// Get data point from Input register buffer
    /// </summary>
    /// <param name="session">associated Modbus session</param>
    /// <param name="element">channel</param>
    /// <param name="modbusDataPoint">MOdbus data point</param>
    /// <returns>bool</returns>
    public static bool GetCoilRegisterDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        ushort modbusDataType = (ushort)element.Modbusdatatype;
        if (modbusDataType == (ushort)ModbusDataType.Coil)
        {
            ushort modbusStartAddress = element.StartAddress;
            long timeMilliSinceEpoch = 0;
            byte[] byteArray = new byte[1];
            if (session.GetcoilRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, modbusStartAddress, modbusDataType, ref byteArray))
            {
                var value = BitConverter.ToBoolean(byteArray, 0);
                modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
                modbusDataPoint.ReadDataValue = value;
                return true;
            }
        }
        else
        {
            throw new InvalidOperationException("GetCoilRegisterDataPoint - Unknown data type");
        }
        return false;
    }

    /// <summary>
    /// Get data point from Input register buffer
    /// </summary>
    /// <param name="uuid">unique identifer</param>
    /// <param name="element">channel</param>
    /// <param name="modbusDataPoint">MOdbus data point</param>
    /// <returns>bool</returns>
    public static bool GetDiscreteInputRegisterDataPoint(ModbusSession session, Channel element, ref ModbusDataPoint modbusDataPoint)
    {
        ushort modbusDataType = (ushort)element.Modbusdatatype;
        if (modbusDataType == (ushort)ModbusDataType.Coil)
        {
            ushort modbusStartAddress = element.StartAddress;
            long timeMilliSinceEpoch = 0;
            byte[] byteArray = new byte[2];
            if (session.GetdiscreteinputRegisterBuffer().GetRegisterValue(ref timeMilliSinceEpoch, modbusStartAddress, modbusDataType, ref byteArray))
            {
                var value = BitConverter.ToBoolean(byteArray, 0);
                modbusDataPoint.MilliSinceEpoch = timeMilliSinceEpoch;
                modbusDataPoint.ReadDataValue = value;
                return true;
            }
        }
        else
        {
            throw new InvalidOperationException("GetDiscreteInputRegisterDataPoint - bad data type");
        }

        return false;
    }

}
