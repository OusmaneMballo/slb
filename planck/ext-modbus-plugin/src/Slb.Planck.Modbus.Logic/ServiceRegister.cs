using System.IO.Abstractions;

using Slb.Planck.Modbus.Logic.ServiceClients;
using Slb.Planck.Modbus.Logic.Configuration;
using Slb.Planck.Modbus.Logic.Connection;
using Slb.Planck.Modbus.Logic.DataPublish;
using Slb.Planck.Modbus.Logic.DataPublish.Handlers;
using Slb.Planck.Modbus.Logic.AuditTrail;
using Slb.Planck.Modbus.Logic.DataHandler;

namespace Slb.Planck.Modbus.Logic;

public static class ServiceRegister
{
    public static IServiceCollection AddLocalServices(this IServiceCollection services)
    {
        services
            .AddSingleton<IFileSystem, FileSystem>()
            .AddSingleton<IActiveWellWatcher, ActiveWellWatcher>()
            .AddSingleton<IModbusDriverClientFactory, ModbusDriverClientFactory>()
            .AddSingleton<IConfigurationConverter, ConfigurationConverter>()
            .AddSingleton<IConfigurationChecker, ConfigurationChecker>()
            .AddSingleton<IModbusConnectionService, ModbusConnectionService>()
            .AddSingleton<IXmlConfigFileChecker, XmlConfigFileChecker>()
            .AddSingleton<IModbusManager, ModbusManager>()
            .AddSingleton<ITimeDataPublisher, TimeDataPublisher>()
            .AddSingleton<ITimeDataClientService, TimeDataClientService>()
            .AddSingleton<IRawDataHandler, RawDataHandler>()
            .AddSingleton<IAuditTrailService, AuditTrailService>()
            .AddSingleton<IDeviceManager, DeviceManager>()
            .AddSingleton<IDeviceConfigurationManager, DeviceConfigurationManager>();

        return services;
    }
}
