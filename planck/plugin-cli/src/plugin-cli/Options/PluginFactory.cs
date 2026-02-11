using System.Xml.Linq;
using Slb.Planck.Tools.PluginCli.Commands.Objects;
using Slb.Planck.Tools.PluginCli.Externals;
using Slb.Planck.Tools.PluginCli.Generators;
using Slb.Planck.Tools.PluginCli.Services;
using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Options;

public class PluginFactory
{
    private readonly ILoggerService _logger;

    public PluginFactory(ILoggerService logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void CreatePlugin(PluginFactoryParameters parameters)
    {
        var pluginType = parameters.NoFrontEnd ? "Backend Only" : "Full";
        var database = parameters.IncludeDatabaseOption ? "Included" : "No included";

        _logger.LogSuccess($"\nGenerating Plugin: {parameters.Name}\n\tBranch: {parameters.RdOption}\n\tType: {pluginType}\n\tSqlLite DB {database}");

        try
        {
            InitProjectRootDirectory(parameters.Location);

            var pluginId = GetPluginId(parameters.Name, parameters.PluginId);

            // Create Back End part
            CreateSolutionFromTemplate(
                parameters.RdOption,
                parameters.Name,
                pluginId,
                parameters.Location,
                parameters.PortNb,
                parameters.NoFrontEnd,
                parameters.IncludeDatabaseOption);

            var projectLibName = parameters.Name + ".Plugin";
            var pluginProject = Path.Combine(parameters.Location, "src", projectLibName, $"{projectLibName}.csproj");

            if (!parameters.IncludeDatabaseOption)
            {
                var databaseProjectLibName = parameters.Name + ".Repository";
                var slnName = "Slb.Planck." + projectLibName + ".sln";
                var slnPath = Path.Combine(parameters.Location, slnName);

                RemoveDatabaseProjectLibFromSln(slnPath, databaseProjectLibName);
            }

            if (!parameters.NoFrontEnd)
            {
                var generatorFrontEnd = new GeneratorFrontEnd(parameters.Location, parameters.Name);
                generatorFrontEnd.CreateFrontEnd();
            }
            BuildProjectLib(pluginProject);

            CleanBuildArtifacts(parameters.Location);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex.Message);
        }
        _logger.LogSuccess($"Plugin generated in: {parameters.Location}");
    }

    private void InitProjectRootDirectory(string projectPath)
    {
        try
        {
            _logger.Log($"Create directory structure for: {projectPath}");
            Directory.CreateDirectory(projectPath + "/src");
            _logger.Log($"Project directory initialized!");
        }
        catch (Exception ex)
        {
            _logger.LogError($"--Error Init: {ex.Message}");
        }
    }

    private void BuildProjectLib(string pluginProject)
    {
        _logger.Log("Building project library ...");

        DotNet.BuildProject(pluginProject);

        _logger.Log("Library build!");
    }

    private void RemoveDatabaseProjectLibFromSln(string slnPath, string content)
    {
        var slnFile = File.ReadAllLines(slnPath).ToList();
        for (var i = 0; i < slnFile.Count(); i++)
        {
            if (slnFile[i].Contains(content))
            {
                slnFile.RemoveAt(i);
                slnFile.RemoveAt(i);
                break;
            }
        }
        File.WriteAllLines(slnPath, slnFile);
    }

    private void CreateSolutionFromTemplate(RDOption rd, string name, string pluginId, string folder, int portNb, bool noFrontEnd, bool noDatabase)
    {
        var command = BuildCommandByRd(rd, name, folder, pluginId, portNb, noFrontEnd, noDatabase);
        DotNet.RunCommand(command);
    }

    private string GetPluginId(string name, string id)
    {
        string pluginId = id;

        if (string.IsNullOrEmpty(id))
        {
            _logger.LogWarning("Plugin Id is empty!");
            pluginId = NamesHelper.BuildPluginId(name);
        }

        if (!NamesHelper.IsPluginIdSyntaxGood(pluginId))
        {
            _logger.LogWarning("Plugin Id syntax is not correct!");
        }

        _logger.LogSuccess($"Plugin id: {pluginId}");

        return pluginId;
    }

    private string BuildCommandByRd(RDOption rd, string name, string folder, string id, int portNb, bool noFrontEnd, bool noDatabase)
    {
        var template = TemplateUtility.GetTemplateShortName(rd);
        _logger.Log($"Creating solution from template: {template}");

        switch (rd)
        {
            case RDOption.rd_24_04:
                return $"new {template} -n {name} -o {folder} --pluginId={id} --portNb={portNb} --includeFE={!noFrontEnd} --includeDB={noDatabase}";
            case RDOption.rd_23_10:
                return $"new {template} -n {name} -o {folder} --portNb={portNb} --includeFE={!noFrontEnd} --includeDB={noDatabase}";
            default:
                return $"new {template} -n {name} -o {folder} --pluginId={id} --portNb={portNb} --includeFE={false} --includeDB={noDatabase}";
        }
    }

    private void CleanBuildArtifacts(string folder)
    {
        _logger.Log("Cleaning temporary files...");

        FileUtility.DeleteFile(Path.Combine(folder, "info.json"));
        FileUtility.DeleteFile(Path.Combine(folder, "package-lock.json"));
        FileUtility.DeleteFile(Path.Combine(folder, ".npmrc"));
        FileUtility.DeleteFile(Path.Combine(folder, "gitignore.txt"));
        FileUtility.DeleteFolder(Path.Combine(folder, "node_modules"));
    }
}