using System.CommandLine;

using Slb.Planck.Tools.PluginCli.Commands;

namespace Slb.Planck.Tools.PluginCli.Services;

public class CommandFactory : ICommandFactory
{
    private readonly IParametersChecker _parametersChecker;
    private readonly IPackageVersionChecker _packageVersionChecker;
    private readonly IPluginStructure _pluginStructure;
    private readonly ILoggerService _logger;
    private readonly IPluginRenameService _pluginRenameService;

    public CommandFactory(
        IParametersChecker parametersChecker,
        IPackageVersionChecker packageVersionChecker,
        IPluginStructure pluginStructure,
        ILoggerService logger,
        IPluginRenameService pluginRenameService)
    {
        _parametersChecker = parametersChecker ?? throw new ArgumentNullException(nameof(parametersChecker));
        _packageVersionChecker = packageVersionChecker ?? throw new ArgumentNullException(nameof(packageVersionChecker));
        _pluginStructure = pluginStructure ?? throw new ArgumentNullException(nameof(pluginStructure));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _pluginRenameService = pluginRenameService ?? throw new ArgumentNullException(nameof(_pluginRenameService));
    }

    public RootCommand CreateCommands()
    {
        var rootCommand = new RootCommand("Extensibility CommandLine Tools");

        rootCommand.AddCommand(NewPluginCommand.CreateCommand(_parametersChecker, _packageVersionChecker, _logger));
        rootCommand.AddCommand(PackCommand.CreateCommand(_pluginStructure, _logger));
        rootCommand.AddCommand(RenameCommand.CreateCommand(_logger, _pluginRenameService));
        rootCommand.AddCommand(UpdateCheckCommand.CreateCommand(_packageVersionChecker, _logger));

        return rootCommand;
    }
}
