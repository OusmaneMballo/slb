using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;

using Slb.Planck.Modbus.Logic.ServiceClients;
using Slb.Planck.Modbus.Logic.DataPublish.Handlers;
using Slb.Planck.Modbus.ModbusDriver;

namespace Slb.Planck.Modbus.Logic.DataPublish;

public class TimeDataPublisher : ITimeDataPublisher
{
    private readonly IActiveWellWatcher _activeWellWatcher;
    private readonly ITimeDataClientService _timeDataClient;
    private readonly IRawDataHandler _rawDataHandler;
    private readonly ILogger _logger;

    public TimeDataPublisher(
        IActiveWellWatcher activeWellClient,
        IRawDataHandler rawDataHandler,
        ITimeDataClientService timeDataClient,
        ILogger logger)
    {
        _activeWellWatcher = activeWellClient.ThrowIfNull<IActiveWellWatcher>(nameof(activeWellClient));
        _timeDataClient = timeDataClient.ThrowIfNull<ITimeDataClientService>(nameof(timeDataClient));
        _rawDataHandler = rawDataHandler.ThrowIfNull<IRawDataHandler>(nameof(rawDataHandler));
        _logger = logger.ThrowIfNull<ILogger>(nameof(logger));
    }

    public async Task<Dictionary<string, string>> Start(IEnumerable<Channel> channels, string producerName, CancellationToken token)
    {
        _logger.LogInformation("TimeDataPublisher - Start");

        var activeWell = await _activeWellWatcher.GetActiveWellAsync(token);
        if ((activeWell==null) || string.IsNullOrEmpty(activeWell.WellId))
        {
            throw new InvalidOperationException("TimeDataPublisher Error: No active well");
        }

        var contextId = await _timeDataClient.CreateWriterContextAsync(activeWell.WellboreId, producerName, token);

        return await _timeDataClient.StartWriterSessionAsync(contextId, channels, token);
    }

    public async Task PublishData(string deviceID, Dictionary<string, string> sessions, IList<ModbusChannelData> dataList, bool toTimeDataService, CancellationToken token)
    {
        _rawDataHandler.SetChannelData(deviceID, dataList);

        if (toTimeDataService)
        {
            await _timeDataClient.SaveDataAsync(sessions, dataList, token);
        }
        else
        {
            await Task.CompletedTask;
        }
    }

    public async Task Stop(Dictionary<string, string> sessions, CancellationToken token)
    {
        _logger.LogInformation("TimeDataPublisher - Stop");
        await _timeDataClient.StopWriterSessionsAsync(sessions, token);
    }
}