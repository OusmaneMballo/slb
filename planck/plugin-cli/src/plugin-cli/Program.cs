using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

using Slb.Planck.Tools.PluginCli.Services;

namespace Slb.Planck.Tools.PluginCli;

public class Program
{
    private static void Main(string[] args)
    {
        var services = CreateServices();

        Application app = services.GetRequiredService<Application>();
        app.Run(args);
    }

    private static ServiceProvider CreateServices()
    {
        var serviceProvider = new ServiceCollection();

        serviceProvider.AddLogging(options =>
        {
            options.ClearProviders();
            options.AddConsole();
        });

        serviceProvider.AddSingleton<IEnvironmentChecker, EnvironmentChecker>();
        serviceProvider.AddSingleton<IParametersChecker, ParametersChecker>();
        serviceProvider.AddSingleton<IPluginStructure, PluginStructure>();
        serviceProvider.AddSingleton<IPackageVersionChecker, PackageVersionChecker>();
        serviceProvider.AddSingleton<ILoggerService, LoggerService>();
        serviceProvider.AddSingleton<ICommandFactory, CommandFactory>();
        serviceProvider.AddSingleton<IPluginRenameService, PluginRenameService>();
        serviceProvider.AddSingleton<Application>();

        return serviceProvider.BuildServiceProvider();
    }
}
