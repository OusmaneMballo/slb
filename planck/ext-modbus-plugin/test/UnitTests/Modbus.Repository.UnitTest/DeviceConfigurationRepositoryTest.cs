using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Modbus.Repository.DataBase;
using Modbus.Repository.Domains;
using Moq;
using Slb.Planck.Modbus.Repository.Repositories;
using Xunit;

namespace Modbus.Repository.UnitTest;

public class DeviceConfigurationRepositoryTest : IDisposable
{
    private readonly SqliteConnection _dbConnection;
    private readonly DeviceConfigurationRepository _deviceConfigurationRepository;

    public DeviceConfigurationRepositoryTest()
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
        _deviceConfigurationRepository = new DeviceConfigurationRepository(serviceScopeFactoryMock.Object);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
        _dbConnection.Dispose();
    }

    [Fact]
    public void ShouldThrownNullExceptionWhenCreateEmptyDeviceConfig()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var emptyDeviceConfiguration = new DeviceConfiguration();

        //Assert
        Assert.ThrowsAsync<ArgumentNullException>(() => _deviceConfigurationRepository.AddAsync(emptyDeviceConfiguration, cancellationToken));
    }

    [Fact]
    public void ShouldThrownNullExceptionWhenCreateEmptyConfiguration()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var deviceWithoutConfig = new DeviceConfiguration("1", "UserName", "Device1_config", "");

        //Assert
        Assert.ThrowsAnyAsync<Exception>(() => _deviceConfigurationRepository.AddAsync(deviceWithoutConfig, cancellationToken));
    }

    [Fact]
    public async void ShouldThrownNullExceptionWhenCreateTwoConfigWithSameTitle()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var deviceConfig1 = new DeviceConfiguration("1", "UserName", "Device1_config", "config");
        var deviceConfig2 = new DeviceConfiguration("1", "UserName", "Device1_config", "config");

        //Act
        await _deviceConfigurationRepository.AddAsync(deviceConfig1, cancellationToken);

        //Assert
        await Assert.ThrowsAnyAsync<Exception>(() => _deviceConfigurationRepository.AddAsync(deviceConfig2, cancellationToken));
    }

    [Fact]
    public async void ShouldGetAllDeviceConfigurations()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var deviceConfig1 = new DeviceConfiguration("1", "UserName", "Device1_config", "config");
        var deviceConfig2 = new DeviceConfiguration("2", "UserName", "Device2_config", "config");

        //Action
        await _deviceConfigurationRepository.AddAsync(deviceConfig1, cancellationToken);
        await _deviceConfigurationRepository.AddAsync(deviceConfig2, cancellationToken);

        //Assert
        Assert.Equal(2, _deviceConfigurationRepository.GetAllAsync(cancellationToken).Result.Count);
    }

    [Fact]
    public async void ShouldDeleteADeviceById()
    {
        //Arrange
        var cancellationToken = new CancellationToken();
        var deviceConfig1 = new DeviceConfiguration("1", "UserName", "Device1_config", "config");
        var deviceConfig2 = new DeviceConfiguration("2", "UserName", "Device2_config", "config");
        await _deviceConfigurationRepository.AddAsync(deviceConfig1, cancellationToken);
        await _deviceConfigurationRepository.AddAsync(deviceConfig2, cancellationToken);

        Assert.Equal(2, _deviceConfigurationRepository.GetAllAsync(cancellationToken).Result.Count);

        //Action
        _deviceConfigurationRepository.Delete(deviceConfig1.Id, cancellationToken);

        //Assert
        Assert.Single(await _deviceConfigurationRepository.GetAllAsync(cancellationToken));
    }

    [Fact]
    public async void TitleShouldBeUnique()
    {
        var cancellationToken = new CancellationToken();
        var deviceConfig1 = new DeviceConfiguration("1", "UserName", "Config-title-1", "config");
        var deviceConfig2 = new DeviceConfiguration("2", "UserName", "Config-title-1", "config");
        await _deviceConfigurationRepository.AddAsync(deviceConfig1, cancellationToken);

        await Assert.ThrowsAnyAsync<InvalidOperationException>(() => _deviceConfigurationRepository.AddAsync(deviceConfig2, cancellationToken));
    }
}
