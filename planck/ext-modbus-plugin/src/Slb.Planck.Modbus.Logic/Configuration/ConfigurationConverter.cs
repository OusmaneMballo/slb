using System.Xml;

using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.Logic.Configuration;

public class ConfigurationConverter : IConfigurationConverter
{
    private readonly ILogger _logger;

    public ConfigurationConverter(ILogger logger)
    {
        _logger = logger.ThrowIfNull(nameof(logger));
    }

    public string ConvertToXml(ModbusConfig content)
    {
        if (content == null)
        {
            _logger.LogError("ConfigurationConverter: Empty configuration object");
            return string.Empty;
        }

        _logger.LogInformation("ConfigurationConverter: Convert from JSON to XML.");

        try
        {
            const string XML_SCHEMA = "http://www.w3.org/2001/XMLSchema-instance";

            XmlDocument doc = new XmlDocument();
            XmlElement root = doc.CreateElement("modBus_Equipment_Definition");
            root.SetAttribute("date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            root.SetAttribute("encodingType", "text");
            root.SetAttribute("version", "1.0");
            XmlAttribute schemaLocationAttribute = doc.CreateAttribute("xsi", "noNamespaceSchemaLocation", XML_SCHEMA);
            schemaLocationAttribute.Value = "ModBus_Equipment_Definition.xsd";
            root.Attributes.Append(schemaLocationAttribute);

            XmlAttribute xsiAttribute = doc.CreateAttribute("xmlns:xsi");
            xsiAttribute.Value = XML_SCHEMA;
            root.Attributes.Append(xsiAttribute);

            doc.AppendChild(root);

            foreach (var equipment in content.Equipments)
            {
                if (equipment.Channels.Count == 0) continue;

                XmlElement register = doc.CreateElement("register");
                register.SetAttribute("slaveId", equipment.ServerId.ToString());

                int totalLength = GetEquipmentMapLength(equipment.Channels);             

                register.SetAttribute("length", totalLength.ToString());
                register.SetAttribute("startAddress", equipment.Channels.Count > 0 ? equipment.Channels.Min(c => c.Address).ToString() : "0");
                register.SetAttribute("modbusFunctionCode", GetFunction(equipment.FunctionCode));
                register.SetAttribute("pollRate", equipment.PollRate.ToString());
                register.SetAttribute("phase", "0");

                XmlElement equipmentElement = doc.CreateElement("equipment");
                equipmentElement.SetAttribute("serialNumber", "1");
                equipmentElement.SetAttribute("name", equipment.Name);
                equipmentElement.SetAttribute("version", "1.0");
                equipmentElement.SetAttribute("type", "FlowMeter");
                equipmentElement.SetAttribute("status", "no");

                foreach (var channel in equipment.Channels)
                {
                    XmlElement channelElement = doc.CreateElement("channel");
                    XmlElement value = doc.CreateElement("value");
                    value.SetAttribute("modbusDataType", GetDataType(channel.DataType));
                    value.SetAttribute("modbusAddress", channel.Address.ToString());
                    value.SetAttribute("acquisitionUnit", channel.Unit);
                    value.SetAttribute("measurementType", "");
                    value.SetAttribute("name", channel.ChannelName);
                    value.SetAttribute("scaling", "");
                    value.SetAttribute("status", "");

                    XmlElement range = doc.CreateElement("range");
                    range.SetAttribute("lower", "0");
                    range.SetAttribute("upper", "");
                    value.AppendChild(range);

                    XmlElement scaling = doc.CreateElement("scaling");
                    scaling.SetAttribute("toMax", "");
                    scaling.SetAttribute("max", "");
                    scaling.SetAttribute("toMin", "");
                    scaling.SetAttribute("min", "");
                    value.AppendChild(scaling);

                    channelElement.AppendChild(value);
                    equipmentElement.AppendChild(channelElement);
                }

                register.AppendChild(equipmentElement);
                root.AppendChild(register);
            }

            var xmlConfig = doc.OuterXml;

            _logger.LogInformation($"Drive XML Config: {xmlConfig}");

            return xmlConfig;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while converting the configuration to XML.");
            throw;
        }
    }

    public static string GetFunction(FunctionCode value)
    {
        return value.ToString().ToUpper();
    }

    public static string GetDataType(DataType value)
    {
        return value.ToString();
    }

    /// <summary>
    /// Compute the length of the modbus map for the equipment
    /// Attention the channel list must be correct (orders and positions)
    /// </summary>
    /// <param name="channels"></param>
    /// <returns></returns>
    public static int GetEquipmentMapLength(IEnumerable<ModbusChannel> channels)
    {
        if(channels.IsEmpty())
        {
            return 0;
        }
        var firstChannel = channels.First();
        var LastChannel = channels.Last();
        return LastChannel.Address - firstChannel.Address + GetDataTypeSize(LastChannel.DataType);
    }

    public static int GetDataTypeSize(DataType dataType)
    {
        switch (dataType)
        {
            case DataType.Coil:
            case DataType.Int16:
            case DataType.Int16SB:
            case DataType.UInt16:
            case DataType.UInt16SB:
                return 1;
            case DataType.UInt32:
            case DataType.UInt32SW:
            case DataType.UInt32SB:
            case DataType.Int32:
            case DataType.Int32SW:
            case DataType.Int32SB:
            case DataType.Float:
            case DataType.FloatSW:
            case DataType.FloatSB:
                return 2;
            case DataType.Double:
            case DataType.Int64:
            case DataType.UInt64:
                return 4;
        }
        return 1;
    }
}
