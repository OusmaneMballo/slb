using System.IO.Compression;

using Slb.Planck.Tools.PluginCli.Externals;
using Slb.Planck.Tools.PluginCli.Services;
using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Options;

public class PluginPacker
{
    private readonly ILoggerService _logger;
    private readonly IPluginStructure _pluginStructure;

    public PluginPacker(
        IPluginStructure pluginStructure,
        ILoggerService logger)
    {
        _pluginStructure = pluginStructure ?? throw new ArgumentNullException(nameof(pluginStructure));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Pack(string folder)
    {
        if (!Directory.Exists(folder))
        {
            throw new PluginCliException($"folder '{folder}' does not exist.");
        }

        folder = Path.GetFullPath(folder); // to be sure to have the full path of the folder
        var pluginPath = _pluginStructure.FindPluginPath(folder);
        if (string.IsNullOrEmpty(pluginPath))
        {
            throw new PluginCliException($"No plugin solution found in '{folder}'.");
        }

        try
        {
            //var slnFile = _pluginStructure.FindSolution(pluginPath);
            var projectFile = _pluginStructure.FindPluginProject(pluginPath);
            var extFolder = _pluginStructure.BuildExtFolderName(folder);
            bool debugMode = _pluginStructure.IsDebugPath(folder);

            _logger.LogSuccess($"Found plugin project: {projectFile}");
            _logger.LogSuccess($"Pack plugin {DebugMessage(debugMode)} for folder: {folder}");

            var buildFolder = Path.Join(extFolder, "temp");
            PrepareBuildFolder(extFolder);

            PluginBuilder(pluginPath, projectFile, buildFolder, debugMode);

            var devVersion = GenerateDevVersion(extFolder);
            var plxFileName = $"{_pluginStructure.GetPluginAssemblyName(projectFile)}-{devVersion}.plx";
            var plxFile = Path.Join(extFolder, plxFileName);

            InjectDevVersion(buildFolder, devVersion);
            InjectDateTime(buildFolder);

            ZipFile.CreateFromDirectory(buildFolder, plxFile);
            Directory.Delete(buildFolder, true);

            _logger.LogSuccess($"plx file generated: {plxFile}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error while generating plx: {ex.Message}");
        }
    }

    private static string GenerateDevVersion(string plxPath)
    {
        var version = string.Empty;
        if (Directory.Exists(plxPath))
        {
            var numberOfFile = Directory.GetFiles(plxPath, "*.plx", SearchOption.AllDirectories).Length + 1;
            version = $"0.0.0-dev{numberOfFile}";
        }
        return version;
    }

    private void InjectDevVersion(string manifestPath, string devVersion)
    {
        if (FileUtility.Injector(Path.Combine(manifestPath, "manifest.json"), "{{version}}", devVersion))
        {
            _logger.Log("Dev version injected in the manifest file");
        }
    }

    private void InjectDateTime(string manifestPath)
    {
        var localDate = DateTime.Now.ToString("G");
        if (FileUtility.Injector(Path.Combine(manifestPath, "manifest.json"), "{{date}}", localDate))
        {
            _logger.Log("Dev Date-Time injected in the manifest file");
        }
    }

    private void PluginBuilder(string pluginPath, string projectFile, string outputPath, bool debugMode)
    {
        // first build the web project
        var webFolder = Path.Join(pluginPath, "web\\");
        if (Directory.Exists(webFolder))
        {
            _logger.Log($"web project founded: {webFolder}");
            Npm.Install(webFolder);
            Npm.Build(webFolder);
        }

        // then take care of python part
        var pyFolder = Path.Join(pluginPath, "py");
        if (Directory.Exists(pyFolder))
        {
            _logger.Log($"python project founded: {pyFolder}");
        }

        // C# part must always built last
        DotNet.PublishProject(projectFile, outputPath, debugMode);
    }

    private void PrepareBuildFolder(string path)
    {
        var buildFolder = Path.Join(path, "temp");
        if (Directory.Exists(buildFolder))
        {
            Directory.Delete(buildFolder, true);
        }
    }

    private static string DebugMessage(bool debugMode)
    {
        return debugMode ? "[Debug]" : string.Empty;
    }
}