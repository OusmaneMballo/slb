using System.CommandLine;

using Slb.Planck.Tools.PluginCli.Options;
using Slb.Planck.Tools.PluginCli.Services;

namespace Slb.Planck.Tools.PluginCli.Commands;

public static class PackCommand
{
    public static Command CreateCommand(IPluginStructure structure, ILoggerService logger)
    {
        var binariesPath = new Argument<string>(
            name: "binariesPath",
            description: "where the plugin binaries ares"
            );

        var command = new Command("pack", "Generate plx file for a plugin")
        {
            binariesPath
        };

        command.SetHandler((binariesPath) =>
        {
            try
            {
                var packer = new PluginPacker(structure, logger);
                packer.Pack(binariesPath);
            }
            catch (Exception e)
            {
                logger.LogError($"\nERROR: {e.Message}");
            }
        }, binariesPath);
        return command;
    }
}
