using System;
using System.Linq;
using Microsoft.Extensions.Options;
using Moq;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Logic.Configuration.Config;
using Slb.Planck.Modbus.Logic.DataHandler;
using Slb.Planck.Modbus.Logic.ServiceClients;
using Slb.Planck.Modbus.Messages.Objects;

namespace Slb.Planck.Modbus.Logic.UnitTest;

[Collection("Modbus.Logic.Collection")]
public class ModbusManagerTests
{

    private Mock<IDeviceManager> _deviceManagerMock;
    private Mock<IActiveWellWatcher> _activeWellWatcherMock;
    private Mock<IConfigurationChecker> _configurationCheckerMock;
    private ConfigurationConverter _configurationConverter;
    private ModbusManager _modbusManager;

    public ModbusManagerTests()
    {
        _activeWellWatcherMock = new Mock<IActiveWellWatcher>();
        _deviceManagerMock = new Mock<IDeviceManager>();
        _configurationCheckerMock = new Mock<IConfigurationChecker>();
        _configurationConverter = new ConfigurationConverter(NullLogger.Instance);

        _modbusManager = new ModbusManager(
            _deviceManagerMock.Object,
            _activeWellWatcherMock.Object,
            _configurationCheckerMock.Object,
            _configurationConverter,
            NullLogger.Instance);
    }

    [Fact]
    public void ShouldCreateDevice()
    {
        var cancellationToken = new CancellationToken();
        _deviceManagerMock.Setup(
            x => x.Create(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), cancellationToken)
            ).Returns(new Device("1", "device1", "127.0.0.1", 502, DeviceState.Ready));
        var device = _modbusManager.Create("device1", "127.0.0.1", 502, cancellationToken);

        Assert.NotNull(device);
        Assert.NotEmpty(device.Id);
        Assert.Equal(DeviceState.Ready, device.State);
        Assert.Empty(device.Configuration.Equipments);
    }

    [Fact]
    public void ShouldGetDeviceWithItsId()
    {
        var cancellationToken = new CancellationToken();
        _deviceManagerMock.Setup(
           x => x.Create(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), cancellationToken)
           ).Returns(new Device("1", "device1", "127.0.0.1", 502, DeviceState.Ready));

        var device = _modbusManager.Create("device1", "127.0.0.1", 502, cancellationToken);
        var deviceFromGet = device; _modbusManager.Get(device.Id, cancellationToken);

        Assert.Equal(deviceFromGet.Id, device.Id);
        Assert.Equal(deviceFromGet.IpAddress, device.IpAddress);
        Assert.Equal(deviceFromGet.PortNumber, device.PortNumber);
        Assert.Equal(deviceFromGet.Configuration, device.Configuration);
    }

    [Fact]
    public void CreateSeveralDevices()
    {
        var cancellationToken = new CancellationToken();
        _deviceManagerMock.Setup(x => x.GetAll(cancellationToken)
        ).Returns(new List<Device>()
        {
            new Device("1", "device1", "127.0.0.1", 502, DeviceState.Ready),
            new Device("2", "device2", "127.0.0.2", 502, DeviceState.Ready)
        });


        var devices = _modbusManager.GetAll(cancellationToken);

        Assert.NotEmpty(devices);
        Assert.Equal(2, devices.ToArray().Length);
    }

    [Fact]
    public void shouldThrownNullExceptionWhenDeletingDevice()
    {
        var cancellationToken = new CancellationToken();
        Assert.Throws<ArgumentNullException>(() => _modbusManager.Delete(string.Empty, cancellationToken));
        Assert.Throws<ArgumentNullException>(() => _modbusManager.Delete(null, cancellationToken));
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
        var deviceWithConf = new Device("1", "device1", "127.0.0.1", 502, DeviceState.Ready);
        deviceWithConf.Configuration = config;
        deviceWithConf.State = DeviceState.Running;

        _deviceManagerMock.Setup(
                x => x.Update(It.IsAny<Device>(), It.IsAny<string>(), cancellationToken)
            ).Returns(deviceWithConf);

        _configurationCheckerMock.Setup(
                x => x.Check(It.IsAny<ModbusConfig>())
            ).Returns(new List<string>());

        var errors = new List<string>();
        var bDeviceUpdated = _modbusManager.Update(deviceWithConf, ref errors, cancellationToken);
        Assert.NotNull(bDeviceUpdated);
    }

    [Fact]
    public void UpdateDevice_WithNullParam()
    {
        _configurationCheckerMock.Setup(
                x => x.Check(It.IsAny<ModbusConfig>())
            ).Returns(new List<string>());

        var cancellationToken = new CancellationToken();
        var errors = new List<string>();
        Assert.Null(_modbusManager.Update(null, ref errors, cancellationToken));
    }

    [Fact]
    public void UpdateDevice_WithEmptyConfig()
    {
        _configurationCheckerMock.Setup(
                x => x.Check(It.IsAny<ModbusConfig>())
            ).Returns(new List<string>() { "error" });

        var cancellationToken = new CancellationToken();
        var device = new Device("1", "device1", "127.0.0.1", 502, DeviceState.Ready);
        device.Configuration = null;

        var errors = new List<string>();
        Assert.Null(_modbusManager.Update(device, ref errors, cancellationToken));
    }

    [Fact]
    public void shouldStartDeviceAcquisition_BadParameters()
    {
        var cancellationToken = new CancellationToken();
        _deviceManagerMock.Setup(x => x.StartAcquisition(It.IsAny<string>(), cancellationToken)).Returns(true);
        var result = _modbusManager.StartAcquisition("1", cancellationToken);

        Assert.Throws<ArgumentNullException>(() => _modbusManager.StartAcquisition(null, cancellationToken));
        Assert.Throws<ArgumentNullException>(() => _modbusManager.StartAcquisition(string.Empty, cancellationToken));
        Assert.True(result);
    }

    [Fact]
    public void shouldStopDeviceAcquisition_BadParameters()
    {
        var cancellationToken = new CancellationToken();
        Assert.Throws<ArgumentNullException>(() => _modbusManager.StopAcquisition(null, cancellationToken));
        Assert.Throws<ArgumentNullException>(() => _modbusManager.StopAcquisition(string.Empty, cancellationToken));
    }

    [Fact(Skip = "problem with the DB context")]
    public void shouldStopDeviceAcquisition()
    {
        var cancellationToken = new CancellationToken();
        var device = _modbusManager.Create("device1", "127.0.0.1", 502, cancellationToken);
        string deviceId = device.Id;
        _modbusManager.StopAcquisition(deviceId, cancellationToken);
    }

    [Fact]
    public void shouldDeletDevice_BadParameters()
    {
        var cancellationToken = new CancellationToken();
        Assert.Throws<ArgumentNullException>(() => _modbusManager.Delete(null, cancellationToken));
        Assert.Throws<ArgumentNullException>(() => _modbusManager.Delete(string.Empty, cancellationToken));
    }
}
