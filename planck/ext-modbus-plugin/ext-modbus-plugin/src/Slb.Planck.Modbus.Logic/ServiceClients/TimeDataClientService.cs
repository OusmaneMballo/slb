using Slb.Planck.Apis.TimeData.Client;

using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.DataPublish;
using Slb.Planck.Modbus.ModbusDriver;

namespace Slb.Planck.Modbus.Logic.ServiceClients;

public class TimeDataClientService : ITimeDataClientService
{
    private readonly ITimeDataClient _timeDataClient;
    private readonly ILogger _logger;

    public TimeDataClientService(ITimeDataClient timeDataClient, ILogger logger)
    {
        _timeDataClient = timeDataClient.ThrowIfNull(nameof(timeDataClient));
        _logger = logger.ThrowIfNull(nameof(logger));
    }

    public async Task<string> CreateWriterContextAsync(string wellboreId, string producerName, CancellationToken token)
    {
        _logger.LogInformation("TimeDataWriter - Create context");
        var contextRequest = TimeDataHelper.CreateWriterContextRequest(wellboreId, producerName);
        var response = await _timeDataClient.GetOrCreateWriterContextAsync(contextRequest, token);
        return response.Context.Id;
    }

    public async Task<Dictionary<string, string>> StartWriterSessionAsync(string contextId, IEnumerable<Channel> channels, CancellationToken token)
    {
        _logger.LogInformation("TimeDataWriter - Start writer sessions");
        var request = TimeDataHelper.CreateWriterSessionRequest(contextId, channels);
        var response = await _timeDataClient.StartWriterSessionsAsync(request, token);
        return response.WriterSessionIds;
    }

    public async Task StopWriterSessionsAsync(Dictionary<string, string> sessions, CancellationToken token)
    {
        _logger.LogInformation("TimeDataWriter - writer sessions do not need to be stopped");
        await Task.CompletedTask;
    }

    public async Task SaveDataAsync(Dictionary<string, string> sessions, IEnumerable<ModbusChannelData> dataList, CancellationToken token)
    {
        if (null != sessions && null != dataList)
        {
            var request = TimeDataHelper.CreateSaveChannelDataRequest(sessions, dataList, _logger);
            await _timeDataClient.SaveChannelDataAsync(request, token);
        }
        else
        {
            _logger.LogError("TimeDataWriter - SaveDataAsync - null sessions or data");
            await Task.CompletedTask;
        }
    }
}
