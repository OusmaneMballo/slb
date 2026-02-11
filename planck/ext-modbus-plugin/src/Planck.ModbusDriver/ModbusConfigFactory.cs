using System;

using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.ModbusDriver;

public static class ModbusConfigFactory
{
    public static ModbusConfig CreateModbusConfig(string xmlConfig, string clientName, ILogger logger)
    {
        if (string.IsNullOrEmpty(xmlConfig))
        {
            throw new ArgumentNullException($"ModbusConfigFactory - {nameof(xmlConfig)} is empty.");
        }

        ModbusMapXmlParser parser = new ModbusMapXmlParser(xmlConfig, clientName, logger);
        if (!parser.XmlFileLoadandValidate())
        {
            throw new InvalidOperationException("ModbusConfigFactory - Unable to load XML config.");
        }

        ModbusConfig config = new ModbusConfig();
        if (!parser.SessionSettingsBuild(config))
        {
            throw new InvalidOperationException("ModbusConfigFactory - Error while initializing session.");
        }
        return config;
    }
}
