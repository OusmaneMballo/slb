using System;
using System.Threading.Tasks;

using Slb.Planck.Core.Logging.Abstractions;

using Slb.Planck.Modbus.Logic.DataPublish;
using Slb.Planck.Modbus.Logic.DataPublish.Handlers;
using Slb.Planck.Modbus.Logic.ServiceClients;
using Slb.Planck.Modbus.ModbusDriver;
using Slb.Planck.Modbus.Messages.Objects;

using Moq;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class TimeDataPublisherTests
{
    private const string WELL_ID = "1234";
    private const string WELLBORE_ID = "abcd";

    private Mock<IActiveWellWatcher> _activeWellWatcherMock = new Mock<IActiveWellWatcher>();
    private Mock<IRawDataHandler> _rawDataHandlerMock = new Mock<IRawDataHandler>();
    private Mock<ITimeDataClientService> _timeDataClientMock = new Mock<ITimeDataClientService>();

    private TimeDataPublisher _timeDataPublisher;

    public TimeDataPublisherTests()
    {
        var activeWell = new ActiveWellContext(WELL_ID, WELLBORE_ID);

        _activeWellWatcherMock.Setup(
            m => m.GetActiveWellAsync(It.IsAny<CancellationToken>())
            ).Returns(() => Task.FromResult(activeWell));

        _timeDataPublisher = new TimeDataPublisher(
            _activeWellWatcherMock.Object,
            _rawDataHandlerMock.Object,
            _timeDataClientMock.Object,
            NullLogger.Instance);
    }

    [Fact]
    public void CreationNullParameters()
    {
        Assert.Throws<ArgumentNullException>(() => new TimeDataPublisher(null, null, null, null));
    }

    [Fact]
    public void Start()
    {
        var channels = new List<Channel>();
        var cancellationToken = new CancellationToken();

        var result = _timeDataPublisher.Start(channels, "Device1", cancellationToken);

        _activeWellWatcherMock.Verify(m =>
            m.GetActiveWellAsync(It.Is<CancellationToken>(x => x == cancellationToken)),
            Times.Once());

        _timeDataClientMock.Verify(m =>
            m.CreateWriterContextAsync(
                It.Is<string>(x => x == WELLBORE_ID),
                It.IsAny<string>(),
                It.Is<CancellationToken>(x => x == cancellationToken)),
            Times.Once());

        _timeDataClientMock.Verify(m =>
            m.StartWriterSessionAsync(
                It.IsAny<string>(),
                It.Is<List<Channel>>(x => x == channels),
                It.Is<CancellationToken>(x => x == cancellationToken)),
            Times.Once());
    }

    [Fact]
    public async void Stop()
    {
        var sessions = CreateSessions();
        var cancellationToken = new CancellationToken();

        await _timeDataPublisher.Stop(sessions, cancellationToken);

        _timeDataClientMock.Verify(m =>
            m.StopWriterSessionsAsync(
                It.Is<Dictionary<string, string>>(x => x == sessions),
                It.Is<CancellationToken>(x => x == cancellationToken)),
            Times.Once());
    }

    [Fact]
    public async void PublishData_Save_ON()
    {
        const string DEVICE_ID = "xyz";
        var sessions = CreateSessions();
        var dataList = CreateModbusChannelData();
        var cancellationToken = new CancellationToken();

        await _timeDataPublisher.PublishData(DEVICE_ID, sessions, dataList, true, cancellationToken);

        _rawDataHandlerMock.Verify(m =>
            m.SetChannelData(It.Is<string>(x => x == DEVICE_ID),
            It.Is<IList<ModbusChannelData>>(x => x == dataList)),
            Times.Once());

        _timeDataClientMock.Verify(m =>
            m.SaveDataAsync(
                It.Is<Dictionary<string, string>>(x => x == sessions),
                It.Is<IList<ModbusChannelData>>(x => x == dataList),
                It.Is<CancellationToken>(x => x == cancellationToken)),
            Times.Once());
    }

    [Fact]
    public async void PublishData_Save_OFF()
    {
        const string DEVICE_ID = "xyz";
        var sessions = CreateSessions();
        var dataList = CreateModbusChannelData();
        var cancellationToken = new CancellationToken();

        await _timeDataPublisher.PublishData(DEVICE_ID, sessions, dataList, false, cancellationToken);

        _rawDataHandlerMock.Verify(m =>
            m.SetChannelData(It.Is<string>(x => x == DEVICE_ID),
            It.Is<IList<ModbusChannelData>>(x => x == dataList)),
            Times.Once());

        _timeDataClientMock.Verify(m =>
            m.SaveDataAsync(
                It.IsAny<Dictionary<string, string>>(),
                It.IsAny<IList<ModbusChannelData>>(),
                It.IsAny<CancellationToken>()),
            Times.Never());
    }

    private static IList<ModbusChannelData> CreateModbusChannelData()
    {
        var dataList = new List<ModbusChannelData>()
        {
            new ModbusChannelData("channel-1", DateTime.UtcNow, 11, "Unit-1"),
            new ModbusChannelData("channel-2", DateTime.UtcNow, 22, "Unit-2"),
        };
        return dataList;
    }

    private static Dictionary<string, string> CreateSessions()
    {
        var sessions = new Dictionary<string, string>()
        {
            {"channel-1", "1"},
            {"channel-2", "2"},
        };
        return sessions;
    }
}