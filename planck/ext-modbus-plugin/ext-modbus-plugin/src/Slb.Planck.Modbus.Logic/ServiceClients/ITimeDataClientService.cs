using Slb.Planck.Modbus.ModbusDriver;

namespace Slb.Planck.Modbus.Logic.ServiceClients;

public interface ITimeDataClientService
{
    Task<string> CreateWriterContextAsync(string wellboreId, string producerName, CancellationToken token);

    Task<Dictionary<string, string>> StartWriterSessionAsync(string contextId, IEnumerable<Channel> channels, CancellationToken token);

    Task StopWriterSessionsAsync(Dictionary<string, string> sessions, CancellationToken token);

    Task SaveDataAsync(Dictionary<string, string> sessions, IEnumerable<ModbusChannelData> dataList, CancellationToken token);
}
