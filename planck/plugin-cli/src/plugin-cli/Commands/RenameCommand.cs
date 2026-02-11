using System.CommandLine;
using Slb.Planck.Tools.PluginCli.Commands.Objects;
using Slb.Planck.Tools.PluginCli.Options;
using Slb.Planck.Tools.PluginCli.Services;

namespace Slb.Planck.Tools.PluginCli.Commands
{
    public static class RenameCommand
    {
        public static Command CreateCommand(ILoggerService logger, IPluginRenameService pluginRenameService)
        {
            var pluginPathOption = new Option<string>(
               name: "--path",
               description: "Path were your plugin project is located ");

            var oldNameOption = new Option<string>(
                name: "--current-name",
                description: "The current name of your plugin");
            oldNameOption.IsRequired = true;

            var NewNameOption = new Option<string>(
                name: "--new-name",
                description: "The new name of your plugin");
            NewNameOption.IsRequired = true;

            var renameCommand = new Command("rename", "Rename a plugin project")
            {
                pluginPathOption,
                oldNameOption,
                NewNameOption
            };

            renameCommand.SetHandler((pluginPath, oldName, newName) => 
            { 
                var pluginRename = new PluginRename(pluginPath, oldName, newName, logger, pluginRenameService);
                pluginRename.RenamePlugin();
            }, pluginPathOption, oldNameOption, NewNameOption);

            return renameCommand;
        }
    }
}
