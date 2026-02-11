using System;
using Microsoft.Extensions.Options;

using Moq;

using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Logic.Configuration.Config;
using Slb.Planck.Modbus.Logic.Connection;
using Slb.Planck.Modbus.Logic.DataPublish;

namespace Slb.Planck.Modbus.Logic.UnitTest;

public class ModbusDriverClientFactoryTests
{
    private Mock<ITimeDataPublisher> _timeDataPublisherMock;

    private IOptions<ModbusOptions> _optionsModbus;
    private IOptions<LogOptions> _optionsLogs;

    private ModbusDriverClientFactory _factory;

    public ModbusDriverClientFactoryTests()
    {
        _timeDataPublisherMock = new Mock<ITimeDataPublisher>();

        _optionsModbus = Options.Create(new ModbusOptions());
        _optionsLogs = Options.Create(new LogOptions());

        _factory = new ModbusDriverClientFactory(
                _timeDataPublisherMock.Object,
                _optionsModbus,
                _optionsLogs,
                NullLogger.Instance);
    }

    [Fact]
    public void BadPrameters()
    {
        Assert.Throws<ArgumentNullException>(() => new ModbusDriverClientFactory(null, null, null, null));
    }

    [Fact]
    public void CreationFail()
    {
        Assert.Null(_factory.CreateClient(null, null, null, -5));
        Assert.Null(_factory.CreateClient("","", "", 502));
    }

    [Fact]
    public void CreationSuccess()
    {
        var goodConfig = TestUtility.GetXmlConfig();

        //_configurationConverterMock.Setup(m => m.ConvertToXml(It.IsAny<string>())).Returns(goodConfig);

        Assert.NotNull(_factory.CreateClient("1234", "Device1", "127.0.0.1", 502));
    }
}
