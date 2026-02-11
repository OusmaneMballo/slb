
using System.IO;

using Microsoft.Extensions.Configuration;

using Slb.Planck.Modbus.Logic.Configuration.Config;

namespace Slb.Planck.Modbus.Logic.UnitTest
{
    public class ConfigurationServiceTests
    {
	    [Fact]
        public void DefaultConfig()
        {
	        var config = new ConfigurationBuilder()
		        .SetBasePath(Directory.GetCurrentDirectory())
		        .AddJsonFile("appsettings.json")
		        .AddEnvironmentVariables()
		        .Build();

	        var logOptions = config.GetSection(LogOptions.Name).Get<LogOptions>();
	        var modbusOptions = config.GetSection(ModbusOptions.Name).Get<ModbusOptions>();
        
            Assert.NotNull(logOptions);
            Assert.NotNull(modbusOptions);

            Assert.False(logOptions.ShowAcquisition);
            Assert.Equal((uint)3000, modbusOptions.RespondTimeout);
            Assert.Equal((uint)1000, modbusOptions.WaitToRetry);
            Assert.Equal((uint)3, modbusOptions.Retries);
            Assert.Equal((uint)1000, modbusOptions.PollFrequency);
            Assert.Equal((uint)100, modbusOptions.Phase);
            Assert.Equal((uint)0, modbusOptions.RetryOnOldResponseThreshold);
        }

        [Fact]
        public void DevConfig()
        {
	        var config = new ConfigurationBuilder()
		        .SetBasePath(Directory.GetCurrentDirectory())
		        .AddJsonFile("appsettings.json")
		        .AddJsonFile("appsettings.Development.json")
				.AddEnvironmentVariables()
		        .Build();

	        var logOptions = config.GetSection(LogOptions.Name).Get<LogOptions>();
	        var modbusOptions = config.GetSection(ModbusOptions.Name).Get<ModbusOptions>();

            Assert.NotNull(logOptions);
            Assert.NotNull(modbusOptions);

            Assert.True(logOptions.ShowAcquisition);
            Assert.Equal((uint)3000, modbusOptions.RespondTimeout);
            Assert.Equal((uint)1000, modbusOptions.WaitToRetry);
            Assert.Equal((uint)3, modbusOptions.Retries);
            Assert.Equal((uint)1000, modbusOptions.PollFrequency);
            Assert.Equal((uint)100, modbusOptions.Phase);
            Assert.Equal((uint)0, modbusOptions.RetryOnOldResponseThreshold);
        }
    }
}
