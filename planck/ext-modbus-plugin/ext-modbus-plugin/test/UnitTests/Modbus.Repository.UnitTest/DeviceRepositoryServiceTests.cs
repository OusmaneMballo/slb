using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using Moq;
using Xunit;

using Modbus.Repository.DataBase;
using Modbus.Repository.Domains;

namespace Modbus.Repository.UnitTest;

public class DeviceRepositoryServiceTests : IDisposable
{
    private readonly SqliteConnection _dbConnection;
    private readonly Repositories.DeviceRepository _deviceRepository;

    public DeviceRepositoryServiceTests()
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
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        _dbConnection.Dispose();
    }

    [Fact]
    public void ShouldThrownNullExceptionWhenCreateEmptyDevice()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var emptyDevice = new Device();

        //Assert
        Assert.ThrowsAsync<ArgumentNullException>(() => _deviceRepository.AddAsync(emptyDevice, cancellationToken));
    }

    [Fact]
    public void ShouldThrownNullExceptionWhenCreateEmptyIpAddressDevice()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var deviceWithoutIpAddress = new Device("1", "Device1", string.Empty, 502, 0, "config");

        //Assert
        Assert.ThrowsAnyAsync<Exception>(() => _deviceRepository.AddAsync(deviceWithoutIpAddress, cancellationToken));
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
        await _deviceRepository.AddAsync(device1, cancellationToken);
        await _deviceRepository.AddAsync(device2, cancellationToken);
        await _deviceRepository.AddAsync(device3, cancellationToken);

        //Assert
        Assert.Equal(3, _deviceRepository.GetAllAsync(cancellationToken).Result.Count);
    }

    [Fact]
    public  async void ShouldUpdateDevice()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var device1 = new Device("1", "Device1", "127.0.0.1", 502, 0, "config-1");
        await _deviceRepository.AddAsync(device1, cancellationToken);

        //Action
        var oldDevice = await _deviceRepository.GetByIdAsync(device1.Id, cancellationToken);
        oldDevice.IpAddress = "127.0.0.2";
        oldDevice.Configuration = "config-2";
        _deviceRepository.UpdateAsync(oldDevice, cancellationToken);
        var newDevice = await _deviceRepository.GetByIdAsync(device1.Id, cancellationToken);

        //Assert
        Assert.Equal(device1.Id, oldDevice.Id);
        Assert.NotEqual("127.0.0.1", newDevice.IpAddress);
        Assert.Equal(newDevice.IpAddress, oldDevice.IpAddress);
        Assert.Equal(newDevice.Configuration, oldDevice.Configuration);
        Assert.Equal(newDevice.Id, oldDevice.Id);
    }

    [Fact]
    public async void shouldDeleteADeviceById()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var device1 = new Device("1", "Device1", "127.0.0.1", 502, 0, "config");
        var device2 = new Device("2", "Device2", "127.0.0.2", 503, 0, "config");
        await _deviceRepository.AddAsync(device1, cancellationToken);
        await _deviceRepository.AddAsync(device2, cancellationToken);

        Assert.Equal(2, _deviceRepository.GetAllAsync(cancellationToken).Result.Count);

        //Action
        _deviceRepository.Delete(device1.Id, cancellationToken);

        //Assert
        Assert.Single(await _deviceRepository.GetAllAsync(cancellationToken));
    }
}