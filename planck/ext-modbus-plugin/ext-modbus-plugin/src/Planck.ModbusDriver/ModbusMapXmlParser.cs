//-----------------------------------------------------------------------
// <copyright file="ModbusMapXmlParser.cs" company="Schlumberger">
//  (c) Copyright Schlumberger, unpublished work. This computer program includes confidential, 
//  proprietary information and is a trade secret of Schlumberger. All use, disclosure, 
//  or reproduction is prohibited unless authorized in writing by an officer of Schlumberger. 
//  All Rights Reserved.
// </copyright>
//-----------------------------------------------------------------------
using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml;
using System.Xml.Schema;

using Slb.Planck.Core.Logging.Abstractions;

namespace Slb.Planck.Modbus.ModbusDriver;

public class ModbusMapXmlParser
{
    private const string XpathModbus = "//modBus_Equipment_Definition/*";
    // xsd file is an embedded resource
    private const string xsdResourceName = "ModBus_Equipment_Definition.xsd";

    private readonly string _xmlConfig;
    private readonly string _driverClientName;
    private readonly ILogger _logger;

    private XmlNode _xmlNode;

    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusMapXmlParser"/> class.
    /// </summary>
    /// <param name="xmlFile">XML file name</param>
    /// <param name="driverClientName">Driver client name</param>
    /// <param name="logger">the logger</param>
    public ModbusMapXmlParser(string xmlConfig, string driverClientName, ILogger logger)
    {
        _xmlConfig = xmlConfig;
        _driverClientName = driverClientName;
        _logger = logger;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ModbusMapXmlParser"/> class.
    /// </summary>
    /// <param name="node">XML node</param>
    public ModbusMapXmlParser(XmlNode node)
    {
        _xmlNode = node;
    }

    /// <summary>
    /// Gets Name
    /// </summary>
    /// <returns>string</returns>
    public string Name
    {
        get
        {
            return _xmlNode.Name;
        }
    }

    /// <summary>
    /// accessor
    /// </summary>
    /// <param name="xpath">xpath</param>
    /// <returns>string</returns>
    public string this[string xpath]
    {
        get
        {
            if (_xmlNode.SelectSingleNode(xpath) != null)
            {
                return _xmlNode.SelectSingleNode(xpath).Value;
            }
            return null;
        }
    }

    /// <summary>
    /// Validate the xml file from the xsd file
    /// </summary>
    /// <returns>bool</returns>
    public bool XmlFileLoadandValidate()
    {
        bool returnCode = true;

        if (!string.IsNullOrEmpty(this._xmlConfig))
        {
            // Replace previous implementation:
            // Due to the obsolescence of 'System.Xml.XmlValidatingReader'
            // http://go.microsoft.com/fwlink/?linkid=14202

            Stream fs = null;
            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                var resourceName = assembly.GetManifestResourceNames().FirstOrDefault(s => s.EndsWith(xsdResourceName, StringComparison.CurrentCultureIgnoreCase));
                fs = assembly.GetManifestResourceStream(resourceName);

                XmlSchema xmlSch = XmlSchema.Read(fs, null);
                var xmlDoc = new XmlDocument();
                var settings = new XmlReaderSettings();
                settings.ValidationType = ValidationType.Schema;
                settings.Schemas.Add(xmlSch);
                settings.CloseInput = true;
                // using statement ensures that Dispose is called even if an exception occurs
                StringReader reader = new StringReader(_xmlConfig);
                using (XmlReader xmlReader = XmlReader.Create(reader, settings))
                {
                    xmlDoc.Load(xmlReader);
                    this._xmlNode = xmlDoc;
                }
            }
            catch (Exception ex)
            {
                SendDriverExceptionMessage($"Exception::XmlFile::XmlfileLoadandValidate - Failed validating xml '{_xmlConfig}': {ex.Message}");
                returnCode = false;
            }
            finally
            {
                if (fs != null)
                {
                    fs.Close();
                }
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(this._xmlConfig))
            {
                SendDriverExceptionMessage("XmlFile::XmlfileLoadandValidate - Empty or null xml configuration file name.");
            }
            returnCode = false;
        }

        return returnCode;
    }

    /// <summary>
    /// Get all
    /// </summary>
    /// <param name="xpath">xpath</param>
    /// <returns>IList</returns>
    public IList All(string xpath)
    {
        IList list = new ArrayList();
        foreach (XmlNode n in _xmlNode.SelectNodes(xpath))
        {
            list.Add(new ModbusMapXmlParser(n));
        }

        return list;
    }

    /// <summary>
    /// Returns attributes
    /// </summary>
    /// <returns>Hashtable</returns>
    public Hashtable ParseAttributes()
    {
        Hashtable table = new Hashtable();

        for (int i = 0; i < _xmlNode.Attributes.Count; i++)
        {
            string key = _xmlNode.Attributes[i].Name;
            string value = _xmlNode.Attributes[i].Value;
            table.Add(key, value);
        }

        return table;
    }

    /// <summary>
    /// SessionSettingsBuild
    /// </summary>
    /// <param name="session">session</param>
    /// <returns>bool</returns>
    public bool SessionSettingsBuild(ModbusConfig config)
    {
        try
        {
            IList modbusRegisterList = All(XpathModbus);
            if (modbusRegisterList.Count == 0)
            {
                SendDriverExceptionMessage("XmlFile::SessionSettingsBuild - Failed to load and parse  modbus configuration file");
                return false;
            }

            foreach (var modbusRegister in modbusRegisterList)
            {
                ProcessModbusRegister((ModbusMapXmlParser)modbusRegister, config);
            }
        }
        catch (Exception ex)
        {
            SendDriverExceptionMessage($"Exception::SessionSettingsBuild - Failed getting modbus data: {ex.Message}");
            return false;
        }

        return true;
    }

    private void ProcessModbusRegister(ModbusMapXmlParser modbusRegister, ModbusConfig config)
    {
        Settings childOfRoot = GetSettings(modbusRegister);
        if (childOfRoot.Type != "register")
        {
            return;
        }

        string uuid;
        if (!BrowsePollSet(childOfRoot, config, out uuid))
        {
            return;
        }

        for (int equipchild = 0; equipchild < childOfRoot.ChildSettings.GetLength(0); equipchild++)
        {
            Settings childOfRegister = childOfRoot.ChildSettings[equipchild];
            if (childOfRegister.Type == "equipment")
            {
                var equipmentvar = new Equipment();
                equipmentvar.Type = childOfRegister.Properties["type"].ToString();
                equipmentvar.EquipmentName = childOfRegister.Properties["name"].ToString();
                equipmentvar.Version = childOfRegister.Properties["version"].ToString();
                equipmentvar.Status = childOfRegister.Properties["status"].ToString();
                equipmentvar.SerialNumber = childOfRegister.Properties["serialNumber"].ToString();
                config.Equipments.Add(equipmentvar);

                for (int indx = 0; indx < childOfRegister.ChildSettings.GetLength(0); indx++)
                {
                    Settings childOfEquipment = childOfRegister.ChildSettings[indx];
                    if (childOfEquipment.Type == "channel")
                    {
                        BrowseChannelTag(childOfEquipment, equipmentvar, uuid);
                    }
                    else if (childOfEquipment.Type == "equipmentStatus")
                    {
                        BrowseEquipmentStatusTag(childOfEquipment, equipmentvar, uuid);
                    }
                    else if (childOfEquipment.Type == "subEquipment")
                    {
                        BrowseSubEquipmentTag(childOfEquipment, equipmentvar, uuid);
                    }
                }
            }
        }
    }


    /// <summary>
    /// LogError
    /// </summary>
    /// <param name="reason">error message</param>
    private void SendDriverExceptionMessage(string reason)
    {
        _logger.LogError($"ModbusMapXmlParser - {this._driverClientName}: {reason}");
    }

    /// <summary>
    /// browse poll set
    /// </summary>
    /// <param name="registerSettings">modbus tag</param>
    /// <param name="sessionModbus">equipment</param>
    /// <param name="uuid">uuid</param>
    /// <returns>bool</returns>
    private bool BrowsePollSet(Settings registerSettings, ModbusConfig config, out string uuid)
    {
        bool browsepollset = false;

        uuid = string.Empty;

        var pollSetvar = new PollSet(this._driverClientName);

        pollSetvar.StartAddressStr = (string)registerSettings.Properties["startAddress"];
        pollSetvar.LengthStr = (string)registerSettings.Properties["length"];
        string functionregister = (string)registerSettings.Properties["modbusFunctionCode"];

        int modbusfunctioncode = 0;

        if (XmlParserHelper.IsValidFunctionRegister(functionregister, ref modbusfunctioncode))
        {
            pollSetvar.ModbusFunctionCodeStr = modbusfunctioncode.ToString();

            pollSetvar.PollRateStr = (string)registerSettings.Properties["pollRate"];
            pollSetvar.PhaseStr = (string)registerSettings.Properties["phase"];
            pollSetvar.SlaveIdStr = (string)registerSettings.Properties["slaveId"];

            pollSetvar.UuidStr = XmlParserHelper.GenerateUniqueID();
            uuid = pollSetvar.UuidStr;

            pollSetvar.FinalizeAndValidate(config);

            if (pollSetvar.PollValidated)
            {
                config.PollSetConfig.Add(pollSetvar);

                browsepollset = true;
            }
        }

        return browsepollset;
    }

    /// <summary>
    /// browse channel tag
    /// </summary>
    /// <param name="modbusTag">modbus tag</param>
    /// <param name="equipment">equipment</param>
    /// <param name="uuid">uuid</param>
    private void BrowseChannelTag(Settings modbusTag, Equipment equipment, string uuid)
    {
        for (int child = 0; child < modbusTag.ChildSettings.GetLength(0); child++)
        {
            if (modbusTag.ChildSettings[child].Type == "value")
            {
                ProcessChannelTagValue(modbusTag.ChildSettings[child], equipment, uuid);
            }
            else if (modbusTag.ChildSettings[child].Type == "status")
            {
                ProcessChannelTagStatus(modbusTag.ChildSettings[child], equipment, uuid);
            }
        }
    }

    private void ProcessChannelTagValue(Settings settings, Equipment equipment, string uuid)
    {
        var newChannel = new Channel(uuid, this._driverClientName);

        newChannel.MeasurementType = (string)settings.Properties["measurementType"];
        newChannel.Status = (string)settings.Properties["status"];
        newChannel.AcquisitionUnit = (string)settings.Properties["acquisitionUnit"];
        newChannel.EquipmentParent = equipment.EquipmentName;
        newChannel.Uuid = uuid;
        newChannel.ChannelName = (string)settings.Properties["name"];
        newChannel.StartAddressStr = (string)settings.Properties["modbusAddress"];
        newChannel.ModbusDataTypeStr = (string)settings.Properties["modbusDataType"];
        string scaling = (string)settings.Properties["scaling"];

        if (string.IsNullOrEmpty(scaling))
        {
            newChannel.ScalingAvailable = "NO";
        }
        else
        {
            newChannel.ScalingAvailable = scaling.Trim().ToUpper();
        }

        newChannel.Modbusdatatype = ModbusDataTypeConverter.GetDataType(newChannel.ModbusDataTypeStr);
        newChannel.Channeldatatype = ChannelDataType.Tag;

        if (null != newChannel.ScalingAvailable && newChannel.ScalingAvailable == "YES")
        {
            for (int littlechild = 0; littlechild < settings.ChildSettings.GetLength(0); littlechild++)
            {
                if (settings.ChildSettings[littlechild].Type == "scaling")
                {
                    newChannel.GetScaling().ProcessMaxStr = (string)settings.ChildSettings[littlechild].Properties["toMax"];
                    newChannel.GetScaling().CurrentMaxStr = (string)settings.ChildSettings[littlechild].Properties["max"];
                    newChannel.GetScaling().ProcessMinStr = (string)settings.ChildSettings[littlechild].Properties["toMin"];
                    newChannel.GetScaling().CurrentMinStr = (string)settings.ChildSettings[littlechild].Properties["min"];
                    newChannel.GetScaling().FinalizeAndValidate();
                }

                if (settings.ChildSettings[littlechild].Type == "range")
                {
                    newChannel.GetRange().UpperRangeStr = (string)settings.ChildSettings[littlechild].Properties["upper"];
                    newChannel.GetRange().LowerRangeStr = (string)settings.ChildSettings[littlechild].Properties["lower"];
                    newChannel.GetRange().FinalizeAndValidate();
                }
            }
        }

        newChannel.FinalizeAndValidate();

        if (newChannel.ChannelValidated)
        {
            equipment.GetAllChannels().Add(newChannel);
        }
    }

    private void ProcessChannelTagStatus(Settings settings, Equipment equipment, string uuid)
    {
        var newChannel = new Channel(uuid, this._driverClientName);

        newChannel.ChannelName = (string)settings.Properties["name"];
        newChannel.BitPosition = Convert.ToUInt16(settings.Properties["bitPosition"]);
        newChannel.StartAddressStr = (string)settings.Properties["modbusAddress"];
        newChannel.ModbusDataTypeStr = (string)settings.Properties["modbusDataType"];
        newChannel.Modbusdatatype = ModbusDataTypeConverter.GetDataType(newChannel.ModbusDataTypeStr);
        newChannel.EquipmentParent = equipment.EquipmentName;
        newChannel.Channeldatatype = ChannelDataType.Status;
        newChannel.FinalizeAndValidate();

        if (newChannel.ChannelValidated)
        {
            equipment.GetAllChannels().Add(newChannel);
        }
    }

    /// <summary>
    /// browse  equipment status
    /// </summary>
    /// <param name="modbusTag">modbus tag</param>
    /// <param name="equipment">equipment</param>
    /// <param name="uuid">uuid</param>
    private void BrowseEquipmentStatusTag(Settings modbusTag, Equipment equipment, string uuid)
    {
        if (modbusTag.ChildSettings[0].Type == "channel")
        {
            BrowseChannelTag(modbusTag.ChildSettings[0], equipment, uuid);
        }
    }

    /// <summary>
    /// browse sub equipment
    /// </summary>
    /// <param name="modbusTag">modbus tag</param>
    /// <param name="equipment">equipment</param>
    /// <param name="uuid">uuid</param>
    private void BrowseSubEquipmentTag(Settings modbusTag, Equipment equipment, string uuid)
    {
        for (int child = 0; child < modbusTag.ChildSettings.GetLength(0); child++)
        {
            if (modbusTag.ChildSettings[child].Type == "channel")
            {
                BrowseChannelTag(modbusTag.ChildSettings[child], equipment, uuid);
            }
            else if (modbusTag.ChildSettings[child].Type == "equipmentStatus")
            {
                BrowseEquipmentStatusTag(modbusTag.ChildSettings[child], equipment, uuid);
            }
            else if (modbusTag.ChildSettings[child].Type == "subEquipment")
            {
                BrowseSubEquipmentTag(modbusTag.ChildSettings[child], equipment, uuid);
            }
        }
    }

    /// <summary>
    /// Get settingse
    /// </summary>
    /// <param name="f">Data Type</param>
    /// <returns>Settings</returns>
    private static Settings GetSettings(ModbusMapXmlParser f)
    {
        var s = new Settings();

        s.Type = f.Name;
        s.Properties = f.ParseAttributes();

        IList allChild = f.All("*");
        if (allChild.Count != 0)
        {
            s.ChildSettings = new Settings[allChild.Count];
            for (int child = 0; child < allChild.Count; child++)
            {
                s.ChildSettings[child] = GetSettings((ModbusMapXmlParser)allChild[child]);
            }
        }

        return s;
    }
}

