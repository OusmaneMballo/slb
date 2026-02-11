using System;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Modbus.Repository.DataBase;
using Modbus.Repository.Services;
using Moq;
using Slb.Planck.Core.Common;
using Slb.Planck.Core.Logging.Abstractions;
using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Logic.Configuration.Config;
using Slb.Planck.Modbus.Logic.DataHandler;
using Slb.Planck.Modbus.Repository.Repositories;

namespace Slb.Planck.Modbus.Logic.UnitTest
{
    [Collection("Modbus.Logic.Collection")]
    public class DeviceConfigurationManagerTest
    {
        private readonly DeviceConfigurationRepository _deviceConfigurationRepository;
        private readonly DeviceConfigurationService _deviceConfigurationService;
        private IOptions<LogOptions> _optionsLogs;

        private DeviceConfigurationManager _deviceConfigurationManager;

        public DeviceConfigurationManagerTest()
        {
            var dbConnection = new SqliteConnection("DataSource=:memory:");
            dbConnection.Open();

            var dbOptions = new DbContextOptionsBuilder<DatabaseContext>().UseSqlite(dbConnection).Options;
            var dbContext = new DatabaseContext(dbOptions);
            dbContext.Database.EnsureCreated();

            var serviceScopeMock = new Mock<IServiceScope>();
            serviceScopeMock.Setup(s => s.ServiceProvider.GetService(typeof(DatabaseContext))).Returns(dbContext);

            var serviceScopeFactoryMock = new Mock<IServiceScopeFactory>();
            serviceScopeFactoryMock.Setup(f => f.CreateScope()).Returns(serviceScopeMock.Object);

            _deviceConfigurationRepository = new DeviceConfigurationRepository(serviceScopeFactoryMock.Object);
            _optionsLogs = Options.Create(new LogOptions());
            _deviceConfigurationService = new DeviceConfigurationService(_deviceConfigurationRepository);
            _deviceConfigurationManager = new DeviceConfigurationManager(_deviceConfigurationService, NullLogger.Instance);

        }

        [Fact]
        public async void ShouldCreateDeviceConfiguration()
        {
            //Arrange
            var cancellationToken = new CancellationToken();
            await _deviceConfigurationManager.Create("testUser1", "Config1", "configuration", cancellationToken);

            //Act
            var devices = _deviceConfigurationManager.GetAll(cancellationToken);

            //Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() =>_deviceConfigurationManager.Create("testUser1", "Config1", string.Empty, cancellationToken));
            await Assert.ThrowsAsync<ArgumentNullException>(() => _deviceConfigurationManager.Create("testUser1", string.Empty, null, cancellationToken));
            //Assert.Single(devices.Result);
        }

        [Fact]
        public async void ShouldGetAllDeviceConfigurations()
        {
            //Arrange
            var cancellationToken = new CancellationToken();
            await _deviceConfigurationManager.Create("testUser1", "Config1", "configuration1", cancellationToken);
            await _deviceConfigurationManager.Create("testUser1", "Config2", "configuration2", cancellationToken);

            //Act
            var devices = _deviceConfigurationManager.GetAll(cancellationToken);

            //Assert
            Assert.Equal(2,devices.Result.Count);
        }
    }
}
