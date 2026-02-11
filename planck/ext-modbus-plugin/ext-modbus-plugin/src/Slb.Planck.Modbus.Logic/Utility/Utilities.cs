using System.Text;

using Newtonsoft.Json;

namespace Slb.Planck.Modbus.Logic.Utility;

public static class Utilities
{
    public static byte[] GetConfigurationBuffer(ModbusConfig config)
    {
        if (config != null)
        {
            string content = JsonConvert.SerializeObject(config);
            if (!string.IsNullOrEmpty(content))
            {
                return Encoding.UTF8.GetBytes(content);
            }
        }
        return Encoding.UTF8.GetBytes(string.Empty);
    }
}
