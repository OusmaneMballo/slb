using System.Collections.Concurrent;

namespace Slb.Planck.Modbus.Logic.DataPublish.Handlers;

public class RawDataHandler : IRawDataHandler
{
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, ModbusChannelData>> _lastChannelData = new();

    public void SetChannelData(string deviceID, IList<ModbusChannelData> dataList)
    {
        var deviceExist = _lastChannelData.TryGetValue(deviceID, out var deviceData);
        if (!deviceExist)
        {
            RegisterNewDevice(deviceID, dataList);
        }
        else
        {
            foreach (var channelData in dataList)
            {
                deviceData[channelData.ChannelName] = channelData;
            }
        }
    }

    public ICollection<ModbusChannelData> GetLatestChannelData(string deviceID)
    {
        if (_lastChannelData.TryGetValue(deviceID, out var values))
        {
            return values.Values.ToList();
        }
        return new List<ModbusChannelData>();
    }

    private void RegisterNewDevice(string deviceID, IList<ModbusChannelData> dataList)
    {
        var channelDictionary = new ConcurrentDictionary<string, ModbusChannelData>();

        foreach (var channelData in dataList)
        {
            channelDictionary[channelData.ChannelName] = channelData;
        }

        _lastChannelData.TryAdd(deviceID, channelDictionary);
    }
}
