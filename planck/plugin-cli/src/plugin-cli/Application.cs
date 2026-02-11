using System.CommandLine;

using Slb.Planck.Tools.PluginCli.Services;
using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli;

public class Application
{
    private readonly ILoggerService _logger;
    private readonly IEnvironmentChecker _envChecker;
    private readonly ICommandFactory _commandFactory;

    public Application(
        IEnvironmentChecker envChecker,
        ICommandFactory commandFactory,
        ILoggerService logger)
    {
        _envChecker = envChecker ?? throw new ArgumentNullException(nameof(envChecker));
        _commandFactory = commandFactory ?? throw new ArgumentNullException(nameof(commandFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Run(string[] args)
    {
        try
        {
            _logger.LogWarning($"\n--- plugin-cli: version {FileUtility.GetCurrentVersion()} ---\n");

            if (!_envChecker.CheckNetFramework())
            {
                _logger.LogError($"\n.NET SDK 6.0 or greater must be installed to run this tool.\n");
                return;
            }

            var commands = _commandFactory.CreateCommands();
            commands.Invoke(args);
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message);
        }
    }
}
