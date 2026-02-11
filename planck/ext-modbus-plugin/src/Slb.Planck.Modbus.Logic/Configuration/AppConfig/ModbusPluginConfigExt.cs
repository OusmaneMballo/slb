namespace Slb.Planck.Modbus.Logic.Configuration.Config;

public static class ModbusPluginConfigExt
{
    public static IServiceCollection AddConfig(
        this IServiceCollection services, IConfiguration config)
    {
        services.Configure<LogOptions>(
            config.GetSection(LogOptions.Name));

        services.Configure<ModbusOptions>(
            config.GetSection(ModbusOptions.Name));

        return services;
    }
}