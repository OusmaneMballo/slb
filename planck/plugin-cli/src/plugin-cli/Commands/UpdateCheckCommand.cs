using System.CommandLine;

using Slb.Planck.Tools.PluginCli.Commands.Objects;
using Slb.Planck.Tools.PluginCli.Services;

namespace Slb.Planck.Tools.PluginCli.Commands
{
    public static class UpdateCheckCommand
    {
        public static Command CreateCommand(
            IPackageVersionChecker packageVersionChecker,
            ILoggerService logger)
        {
            var rdOption = new Option<RDOption>(
                name: "--rd",
                description: "the branch to target",
                getDefaultValue: () => RDOption.master);

            var command = new Command("update-check", "Check for updates to the plugin-cli") 
            { 
                rdOption 
            };

            command.SetHandler((rdOption) =>
                {
                    try
                    {
                        packageVersionChecker.CheckPluginCli();
                        packageVersionChecker.CheckPluginTemplateLocal(rdOption);
                        packageVersionChecker.CheckPluginTemplateOnLine(rdOption);
                    }
                    catch (Exception e)
                    {
                        logger.LogError($"\nERROR: {e.Message}");
                    }
                }, rdOption);

            return command;
        }
    }
}
