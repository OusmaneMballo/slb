namespace Slb.Planck.Modbus.Logic.Configuration;

public interface IConfigurationConverter
{
    string ConvertToXml(ModbusConfig content);
}
