using System;

using Moq;

using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.AuditTrail;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class AuditTrailServiceTests
{
    private readonly Mock<ILogger> _logger;
    private readonly AuditTrailService _auditTrailService;

    public AuditTrailServiceTests()
    {
        _logger = new Mock<ILogger>();
        _auditTrailService = new AuditTrailService(_logger.Object);
    }

    [Fact]
    public void LogDeviceCreated()
    {
        const string id = "abcdef";
        const string address = "127.0.0.1";
        const int port = 502;

        int logCount = 0;
        _logger.Setup(logger => logger.Log(
                 LogLevel.Information,
                 It.IsAny<Exception>(),
                 It.Is<string>(msg => 
                                msg.StartsWith("Tracking Event EventType") && 
                                msg.EndsWith("Connect") && 
                                msg.Contains(address) &&
                                msg.Contains(id)
                                ),
                 It.IsAny<object[]>()
             )
         ).Callback(() => logCount++);
        
        _auditTrailService.LogDeviceCreated(id, address, port);

        Assert.Equal(1, logCount);
    }

    [Fact]
    public void LogDeviceStarted()
    {
        const string id= "abcdef";
        int logCount = 0;
        _logger.Setup(logger => logger.Log(
                 LogLevel.Information,
                 It.IsAny<Exception>(),
                 It.Is<string>(msg =>
                                msg.StartsWith("Tracking Event EventType") &&
                                msg.EndsWith("Connect") &&
                                msg.Contains(id)
                                ),
                 It.IsAny<object[]>()
             )
         ).Callback(() => logCount++);

        _auditTrailService.LogDeviceStarted(id);

        Assert.Equal(1, logCount);
    }

    [Fact]
    public void LogDeviceStopped()
    {
        const string id = "abcdef";
        int logCount = 0;
        _logger.Setup(logger => logger.Log(
                 LogLevel.Information,
                 It.IsAny<Exception>(),
                 It.Is<string>(msg =>
                                msg.StartsWith("Tracking Event EventType") &&
                                msg.EndsWith("Connect") &&
                                msg.Contains(id)
                                ),
                 It.IsAny<object[]>()
             )
         ).Callback(() => logCount++);

        _auditTrailService.LogDeviceStopped(id);

        Assert.Equal(1, logCount);
    }
}
