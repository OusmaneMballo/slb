using System;

using Microsoft.Extensions.Options;

using Moq;

using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.Connection;
using Slb.Planck.Modbus.Logic.AuditTrail;
using Slb.Planck.Modbus.Logic.Configuration.Config;
using Slb.Planck.Modbus.Logic.DataPublish;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class ModbusConnectionServiceTests
{
    private Mock<IModbusDriverClientFactory> _factoryMock;

    private Mock<ITimeDataPublisher> _timeDataPublisherMock; 
    private Mock<IAuditTrailService> _auditTrailServiceMock;
    private IOptions<ModbusOptions> _optionsModbus;
    private IOptions<LogOptions> _optionsLogs;

    private ModbusConnectionService _connectionService;

    public ModbusConnectionServiceTests()
    {
        _factoryMock = new Mock<IModbusDriverClientFactory>();
        _timeDataPublisherMock = new Mock<ITimeDataPublisher>();
        _auditTrailServiceMock = new Mock<IAuditTrailService>();
        _optionsModbus = Options.Create(new ModbusOptions());
        _optionsLogs = Options.Create(new LogOptions());

        _factoryMock.Setup(m => m.CreateClient(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()))
                    .Returns(new ModbusDriverClient(
                        _timeDataPublisherMock.Object,
                        _optionsModbus,
                        _optionsLogs,
                        NullLogger.Instance));

        _connectionService = new ModbusConnectionService(
             _factoryMock.Object,
             _auditTrailServiceMock.Object,
             NullLogger.Instance);
    }

    [Fact]
    public void CreationBadParams()
    {
        Assert.Throws<ArgumentNullException>(() => new ModbusConnectionService(null, null, null));
    }

    [Fact]
    public void Init_Start_Stop()
    {
        const string deviceID = "123";
        const string deviceName = "Device1";
        const string address = "127.0.0.1";
        const int portNb = 502;

        var xmlConfig = TestUtility.GetXmlConfig();
        Assert.True(_connectionService.Create(deviceID, deviceName, address, portNb));

        _factoryMock.Verify( m => m.CreateClient(
            It.Is<string>(x => x == deviceID),
            It.Is<string>(x => x == deviceName),
            It.Is<string>(x => x == address),
            It.Is<int>(x => x == portNb)),
            Times.Once());
    }

    [Fact]
    public void Start_BadDevice()
    {
        Assert.False(_connectionService.Start("1234"));
    }

    [Fact]
    public void Stop_BadDevice()
    {
        Assert.False(_connectionService.Stop("1234"));
    }
}
