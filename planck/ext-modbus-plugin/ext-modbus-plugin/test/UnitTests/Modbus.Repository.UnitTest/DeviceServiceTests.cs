using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Moq;
using Xunit;

using Modbus.Repository.DataBase;
using Modbus.Repository.Domains;
using Modbus.Repository.Services;

namespace Modbus.Repository.UnitTest;

public class DeviceServiceTests : IDisposable
{
    private readonly SqliteConnection _dbConnection;
    private readonly Repositories.DeviceRepository _deviceRepository;
    private readonly DeviceRepositoryService _deviceDataService;

    public DeviceServiceTests()
    {
        _dbConnection = new SqliteConnection("DataSource=:memory:");
        _dbConnection.Open();

        var dbOptions = new DbContextOptionsBuilder<DatabaseContext>().UseSqlite(_dbConnection).Options;
        var dbContext = new DatabaseContext(dbOptions);
        dbContext.Database.EnsureCreated();
        var serviceScopeMock = new Mock<IServiceScope>();
        serviceScopeMock.Setup(s => s.ServiceProvider.GetService(typeof(DatabaseContext))).Returns(dbContext);

        var serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
        serviceScopeFactoryMock.Setup(f => f.CreateScope()).Returns(serviceScopeMock.Object);

        _deviceRepository = new Repositories.DeviceRepository(serviceScopeFactoryMock.Object);
        _deviceDataService = new DeviceRepositoryService(_deviceRepository);
    }

    [Fact]
    public void ShouldThrownNullExceptionWhenCreateEmptyDevice()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var emptyDevice = new Device();

        //Assert
        Assert.ThrowsAsync<ArgumentNullException>(() => _deviceDataService.AddDeviceAsync(emptyDevice, cancellationToken));
    }

    [Fact]
    public void ShouldCreateAndReturnIdDevice()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var device = new Device("1", "Device1", "127.0.0.1", 502, 0, "config");

        //Action
        var idDevice = _deviceDataService.AddDeviceAsync(device, cancellationToken);

        //Assert
        Assert.NotNull(idDevice);
        Assert.Equal("1", idDevice.Result);
    }

    [Fact]
    public async void ShouldGetAllDevices()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var device1 = new Device("1", "Device1", "127.0.0.1", 502, 0, "config");
        var device2 = new Device("2", "Device2", "127.0.0.2", 503, 0, "config");
        var device3 = new Device("3", "Device3", "127.0.0.3", 504, 0, "config");

        //Action
        await _deviceDataService.AddDeviceAsync(device1, cancellationToken);
        await _deviceDataService.AddDeviceAsync(device2, cancellationToken);
        await _deviceDataService.AddDeviceAsync(device3, cancellationToken);
        var length = await _deviceDataService.GetAllDevicesAsync(cancellationToken);

        //Assert
        Assert.Equal(3, length.Count);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        _dbConnection.Dispose();
    }

    [Fact]
    public async void ShouldGetDeviceById()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var device1 = new Device("1", "Device1", "127.0.0.1", 502, 0, "config");
        var device2 = new Device("2", "Device2", "127.0.0.2", 503, 0, "config");
        var device3 = new Device("3", "Device3", "127.0.0.3", 504, 0, "config");

        //Action
        await _deviceDataService.AddDeviceAsync(device1, cancellationToken);
        await _deviceDataService.AddDeviceAsync(device2, cancellationToken);
        await _deviceDataService.AddDeviceAsync(device3, cancellationToken);

        //Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => _deviceDataService.GetDeviceByIdAsync(string.Empty, cancellationToken));
        Assert.Equal(device2, _deviceDataService.GetDeviceByIdAsync(device2.Id, cancellationToken).Result);
    }

    [Fact]
    public async void ShouldDeleteDeviceById()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var device1 = new Device("1", "Device1", "127.0.0.1", 502, 0, "config");
        var device2 = new Device("2", "Device2", "127.0.0.2", 503, 0, "config");

        //Action
        await _deviceDataService.AddDeviceAsync(device1, cancellationToken);
        await _deviceDataService.AddDeviceAsync(device2, cancellationToken);
        _deviceDataService.DeleteDevice(device1.Id, cancellationToken);

        //Assert
        Assert.Single(await _deviceDataService.GetAllDevicesAsync(cancellationToken));
    }

    [Fact]
    public async void ShouldUpdateDevice()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var device = new Device("1", "Device1", "127.0.0.1", 502, 0, "config-1");
        await _deviceRepository.AddAsync(device, cancellationToken);

        //Action
        var oldDevice = await _deviceDataService.GetDeviceByIdAsync(device.Id, cancellationToken);
        oldDevice.IpAddress = "127.0.0.2";
        oldDevice.Configuration = "config-2";
        _deviceDataService.UpdateDeviceAsync(oldDevice, cancellationToken);
        var newDevice = await _deviceDataService.GetDeviceByIdAsync(device.Id, cancellationToken);

        //Assert
        Assert.Equal(device.Id, oldDevice.Id);
        Assert.NotEqual("127.0.0.1", newDevice.IpAddress);
        Assert.Equal(newDevice.IpAddress, oldDevice.IpAddress);
        Assert.Equal(newDevice.Configuration, oldDevice.Configuration);
        Assert.Equal(newDevice.Id, oldDevice.Id);
    }

    [Fact]
    public async void ShouldReturnFullDeviceAddress()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var device = new Device("1", "Device1", "127.0.0.1", 502, 0, "config");

        //Action
        await _deviceDataService.AddDeviceAsync(device, cancellationToken);
        var fullAddress = _deviceDataService.GetFullDeviceAddress(device.Id, cancellationToken);

        //Assert
        Assert.NotEmpty(fullAddress);
        Assert.Equal("127.0.0.1:502", fullAddress);
        Assert.ThrowsAny<Exception>(() => _deviceDataService.GetFullDeviceAddress("5", cancellationToken));
    }
}
