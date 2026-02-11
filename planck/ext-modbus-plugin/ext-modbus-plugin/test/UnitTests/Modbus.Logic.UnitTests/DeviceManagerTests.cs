using System.Linq;
using Microsoft.Extensions.Options;
using Modbus.Repository.Repositories;
using Modbus.Repository.Services;
using Moq;
using Newtonsoft.Json;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Logic.Configuration.Config;
using Slb.Planck.Modbus.Logic.Connection;
using Slb.Planck.Modbus.Logic.DataHandler;
using Slb.Planck.Modbus.Logic.DataPublish;
using Slb.Planck.Modbus.Logic.ServiceClients;
using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Logic.UnitTest;

[Collection("Modbus.Logic.Collection")]
public class DeviceManagerTests
{
    private readonly DeviceRepository _deviceRepository;
    private readonly DeviceRepositoryService _deviceRepositoryService;
    private Mock<IModbusConnectionService> _modbusConnectionServiceMock;
    private Mock<ITimeDataPublisher> _timeDataPublisherMock;
    private IOptions<ModbusOptions> _optionsModbus;
    private IOptions<LogOptions> _optionsLogs;

    private XmlConfigFileChecker _xmlConfigFileChecker;
    private ConfigurationConverter _configurationConverter;

    private DeviceManager _deviceManager;

    public DeviceManagerTests()
    {
        _deviceRepository = TestUtility.CreateTestDatabase();
        _deviceRepositoryService = new DeviceRepositoryService(_deviceRepository);

        _modbusConnectionServiceMock = new Mock<IModbusConnectionService>();
        _xmlConfigFileChecker = new XmlConfigFileChecker(NullLogger.Instance);
        _configurationConverter = new ConfigurationConverter(NullLogger.Instance);
        _timeDataPublisherMock = new Mock<ITimeDataPublisher>();
        _optionsModbus = Options.Create(new ModbusOptions());
        _optionsLogs = Options.Create(new LogOptions());

        _deviceManager = new DeviceManager(
            _modbusConnectionServiceMock.Object,
            _deviceRepositoryService,
            NullLogger.Instance
            );

        _modbusConnectionServiceMock.Setup(
            m => m.Create(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns(true);
        _modbusConnectionServiceMock.Setup(
           m => m.GetClientById(It.IsAny<string>())).Returns(new ModbusDriverClient(
                        _timeDataPublisherMock.Object,
                        _optionsModbus,
                        _optionsLogs,
                        NullLogger.Instance));
        _modbusConnectionServiceMock.Setup(
           m => m.Stop(It.IsAny<string>())).Returns(true);
    }

    [Fact]
    public void ShouldCreateDevice()
    {
        var cancellationToken = new CancellationToken();
        var device = _deviceManager.Create("device1", "127.0.0.1", 502, cancellationToken);

        Assert.NotNull(device);
        Assert.NotEmpty(device.Id);
        Assert.Null(device.Configuration);
        Assert.Equal(DeviceState.Draft, device.State);
    }

    [Fact]
    public void ShouldGetDeviceWithItsId()
    {
        var cancellationToken = new CancellationToken();
        var device = _deviceManager.Create("device1", "127.0.0.1", 502, cancellationToken);
        var deviceFromGet = device; _deviceManager.Get(device.Id, cancellationToken);

        Assert.Equal(deviceFromGet.Id, device.Id);
        Assert.Equal(deviceFromGet.IpAddress, device.IpAddress);
        Assert.Equal(deviceFromGet.PortNumber, device.PortNumber);
        Assert.Equal(deviceFromGet.Configuration, device.Configuration);
    }

    [Fact]
    public void CreateSeveralDevices()
    {
        var cancellationToken = new CancellationToken();
        _deviceManager.Create("device1", "127.0.0.1", 502, cancellationToken);
        _deviceManager.Create("device2", "127.0.0.2", 502, cancellationToken);
        var devices = _deviceManager.GetAll(cancellationToken);

        Assert.NotEmpty(devices);
        Assert.Equal(2, devices.ToArray().Length);
    }

    [Fact]
    public void shouldDeleteADeviceById()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        _modbusConnectionServiceMock.Setup(
            m => m.Create(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Returns(true);

        var device = _deviceManager.Create("device1", "127.0.0.1", 502, cancellationToken);
        Assert.NotNull(device);
        _deviceManager.Create("device2", "127.0.0.2", 502, cancellationToken);
        Assert.Equal(2, _deviceManager.GetAll(cancellationToken).Count());

        //Act
        _deviceManager.Delete(device.Id, cancellationToken);
        Assert.Single(_deviceManager.GetAll(cancellationToken));
    }

    [Fact]
    public void UpdateDevice()
    {
        ModbusConfig config = new ModbusConfig
        {
            Equipments = new List<ModbusEquipment>
            {
                new ModbusEquipment
                {
                    Name = "equipment1",
                    ServerId = 1,
                    Channels = new List<ModbusChannel>
                    {
                        new ModbusChannel
                        {
                            DataType = DataType.Int16SB,
                            Address = ushort.Parse("1"),
                            ChannelName = "channel1",
                            Unit = "unit1"
                        }
                    }
                }
            }
        };
        var cancellationToken = new CancellationToken();
        var device = _deviceManager.Create("device1", "127.0.0.1", 502, cancellationToken);
        device.Configuration = config;
        var configuration = _configurationConverter.ConvertToXml(device.Configuration);
        _deviceManager.Update(device, configuration, cancellationToken);

        var updatedDevice = _deviceManager.Get(device.Id, cancellationToken);
        Assert.NotNull(updatedDevice);
        var obj1Str = JsonConvert.SerializeObject(config);
        var obj2Str = JsonConvert.SerializeObject(updatedDevice.Configuration);
        Assert.Equal(obj1Str, obj2Str);
    }

    [Fact]
    public void shouldStartDeviceAcquisition()
    {
        var cancellationToken = new CancellationToken();
        const string deviceId = "1";
        _deviceManager.StartAcquisition(deviceId, cancellationToken);
        _modbusConnectionServiceMock.Verify(
            m => m.Start(It.Is<string>(p => p == deviceId)),
            Times.Once());
    }

    [Fact]
    public void shouldStopDeviceAcquisition()
    {
        var cancellationToken = new CancellationToken();
        var device = _deviceManager.Create("Stoped", "127.0.0.1", 502, cancellationToken);
        _deviceManager.UpdateDeviceState(device.Id, DeviceState.Running, cancellationToken);

        var deviceRunning = _deviceManager.Get(device.Id, cancellationToken);
        var result = _deviceManager.StopAcquisition(device.Id, cancellationToken);
        var deviceStoped = _deviceManager.Get(device.Id, cancellationToken);

        Assert.True(result);
        Assert.Equal(DeviceState.Running, deviceRunning.State);
        Assert.Equal(DeviceState.Ready, deviceStoped.State);
    }
}
