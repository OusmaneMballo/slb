using Microsoft.Extensions.DependencyInjection;
using Slb.Acquisition.OpcUa.Driver;
using Slb.Planck.Acquisition.OpcUa.Services;

namespace Slb.Planck.Acquisition.OpcUa;

public static class ServiceRegister
{
	public static IServiceCollection AddOpcUaPluginServices(this IServiceCollection services)
	{
        services.AddOpcUaDriverServices();
        services.AddSingleton<IOpcUaDriverService, OpcUaDriverService>();
        return services;
	}
}
