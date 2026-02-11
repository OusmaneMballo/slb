using Microsoft.Extensions.DependencyInjection;

namespace Slb.Acquisition.OpcUa.Driver;

public static class ServiceRegister
{
	public static IServiceCollection AddOpcUaDriverServices(this IServiceCollection services)
	{
        services.AddSingleton<IOpcUaDriver, OpcUaDriver>();
		return services;
	}
}
