using System.CommandLine;

using Slb.Planck.Tools.PluginCli.Commands.Objects;
using Slb.Planck.Tools.PluginCli.Options;
using Slb.Planck.Tools.PluginCli.Services;

namespace Slb.Planck.Tools.PluginCli.Commands;

public static class NewPluginCommand
{
    public static Command CreateCommand(
        IParametersChecker parametersChecker,
        IPackageVersionChecker packageVersionChecker,
        ILoggerService logger)
    {
        var pluginNameOption = new Option<string>(
            name: "--name",
            description: "Name of the plugin. i.e. Helloworld");
        pluginNameOption.IsRequired = true;

        var pathOption = new Option<string>(
            name: "--path",
            description: "Path were you want to create the plugin project");

        var pluginIdOption = new Option<string>(
            name: "--plugin-id",
            description: "id of the plugin [default: slb-name]");

        var portOption = new Option<int>(
            name: "--port",
            description: "The port number of the plugin for debugging",
            getDefaultValue: () => 12321);

        var noFrontendOption = new Option<bool>(
            name: "--no-frontend",
            description: "if specified the plugin has no Front End (BackEnd only)",
            getDefaultValue: () => false);

        var includeDatabaseOption = new Option<bool>(
            name: "--include-db",
            description: "If specified a SQLite database is included",
            getDefaultValue: () => false);

        var rdOption = new Option<RDOption>(
           name: "--rd",
           description: "the branch to target",
           getDefaultValue: () => RDOption.master);

        var newPluginCommand = new Command("new-plugin", "Create a new plugin project") {
            pluginNameOption,
            pathOption,
            pluginIdOption,
            portOption,
            noFrontendOption,
            includeDatabaseOption,
            rdOption
        };

        newPluginCommand.SetHandler((plgName, path, id, port, noFrontendOption, includeDatabaseOption, rdOption) =>
        {
            try
            {
                PluginFactoryParameters parameters = new PluginFactoryParameters(plgName, path, id, port, noFrontendOption, includeDatabaseOption, rdOption);
                parametersChecker.CheckParameters(parameters);

                packageVersionChecker.CheckPluginTemplateLocal(rdOption);

                var template = new PluginFactory(logger);
                template.CreatePlugin(parameters);
            }
            catch (Exception e)
            {
                logger.LogError($"\nERROR: {e.Message}");
            }
        }, pluginNameOption, pathOption, pluginIdOption, portOption, noFrontendOption, includeDatabaseOption, rdOption);

        return newPluginCommand;
    }
}
