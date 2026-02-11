using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Modbus.Repository.DataBase;
using Modbus.Repository.Domains;
using Modbus.Repository.Services;
using Moq;
using Slb.Planck.Modbus.Repository.Repositories;
using Xunit;

namespace Modbus.Repository.UnitTest
{
    public class DeviceConfigurationServiceTest : IDisposable
    {
        private readonly SqliteConnection _dbConnection;

        private readonly DeviceConfigurationRepository _deviceConfigRepository;
        private readonly DeviceConfigurationService _deviceConfigurationService;

        public DeviceConfigurationServiceTest()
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

            _deviceConfigRepository = new DeviceConfigurationRepository(serviceScopeFactoryMock.Object);
            _deviceConfigurationService = new DeviceConfigurationService(_deviceConfigRepository);
        }

        [Fact]
        public void ShouldThrownNullExceptionWhenCreateEmptyDeviceConfig()
        {
            //Arrange
            var cancellationToken = new CancellationToken();
            var emptyDevice = new DeviceConfiguration();

            //Assert
            Assert.ThrowsAsync<ArgumentNullException>(() => _deviceConfigurationService.AddAsync(string.Empty, string.Empty, string.Empty, cancellationToken));
        }

        [Fact]
        public async void ShouldCreateDeviceConfig()
        {
            //Arrange
            var cancellationToken = new CancellationToken();
            await _deviceConfigurationService.AddAsync("omballo", "config1", "config", cancellationToken);

            //Action
            var newDeviceCreated = _deviceConfigurationService.GetAllAsync(cancellationToken).Result[0];

            //Assert
            Assert.NotNull(newDeviceCreated);
            Assert.NotEmpty(newDeviceCreated.Id);
        }

        [Fact]
        public async void ShouldGetAllDevices()
        {
            //Arrange
            var cancellationToken = new CancellationToken();
            await _deviceConfigurationService.AddAsync("omballo", "config1", "config", cancellationToken);
            await _deviceConfigurationService.AddAsync("omballo", "config2", "config", cancellationToken);

            //Action
            
            var configs = await _deviceConfigurationService.GetAllAsync(cancellationToken);

            //Assert
            Assert.Equal(2, configs.Count);
        }

        public void Dispose()
        {
            GC.SuppressFinalize(this);
            _dbConnection.Dispose();
        }
    }
}
