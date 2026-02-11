using System;
using System.Net.Sockets;
using System.IO.Ports;

using NModbus;
using NModbus.Serial;

using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.ModbusDriver;

public static class ModbusDriverFactory
{
    /// <summary>
    /// Modbus library creation .
    /// </summary>
    /// <param name="tcpClient">tcpClient</param>
    /// <returns>ModbusIpMaster</returns>
    public static IModbusMaster CreateModbusMasterIp(TcpClient tcpClient, ModbusConfig config, ILogger logger, bool logDriver)
    {
        IModbusMaster modbusMaster = null;
        try
        {
            ModbusFactory factory = CreateFactory(logger, logDriver);

            modbusMaster = factory.CreateMaster(tcpClient);

            modbusMaster.Transport.ReadTimeout = (int)config.RespondTimeout;
            modbusMaster.Transport.Retries = (int)config.Retries;
            modbusMaster.Transport.WaitToRetryMilliseconds = (int)config.WaitToRetryMilliseconds;
            modbusMaster.Transport.RetryOnOldResponseThreshold = config.RetryOnOldResponseThreshold;
        }
        catch (Exception ex)
        {
            logger.LogError($"ModbusDriverFactory - Driver creation error: {ex.Message}");
        }
        return modbusMaster;
    }

    /// <summary>
    /// Modbus library creation .
    /// </summary>
    /// <param name="serialPort">serialPort</param>
    /// <returns>ModbusSerialMaster</returns>
    public static IModbusSerialMaster CreateModbusMasterSerial(SerialPort serialPort, ModbusConfig config, ILogger logger, bool logDriver)
    {
        IModbusSerialMaster modbusMaster = null;
        try
        {
            ModbusFactory factory = CreateFactory(logger, logDriver);

            modbusMaster = factory.CreateRtuMaster(new SerialPortAdapter(serialPort));

            modbusMaster.Transport.ReadTimeout = (int)config.RespondTimeout;
            modbusMaster.Transport.Retries = (int)config.Retries;
            modbusMaster.Transport.WaitToRetryMilliseconds = (int)config.WaitToRetryMilliseconds;
        }
        catch (Exception ex)
        {
            logger.LogError($"ModbusDriverFactory - Driver creation error: {ex.Message}");
        }
        return modbusMaster;
    }

    private static ModbusFactory CreateFactory(ILogger logger, bool logDriver)
    {
        if (logDriver)
        {
            var modbusLogger = new ModbusDriverLogger(logger);
            return new ModbusFactory(null, false, modbusLogger);
        }
        return new ModbusFactory();
    }
}
