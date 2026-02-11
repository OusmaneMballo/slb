
using Slb.Planck.Tools.PluginCli.Externals;
using Slb.Planck.Tools.PluginCli.Properties;
using Slb.Planck.Tools.PluginCli.Utilities;
using Newtonsoft.Json.Linq;

namespace Slb.Planck.Tools.PluginCli.Generators;

public class GeneratorFrontEnd
{
    private readonly string _rootPath;
    private readonly string _webPath;
    private readonly string _manifestPath;
    private readonly string _pluginName;

    public GeneratorFrontEnd(string rootPath, string pluginName)
    {
        _rootPath = rootPath;
        _pluginName = pluginName;
        _webPath = Path.Combine(rootPath, "web");
        _manifestPath = Path.Combine(rootPath, "src", $"{_pluginName}.Plugin", "manifest.json");
    }

    public void CreateFrontEnd()
    {
        try
        {
            ConsoleLogger.Log("Creating web part...");

            CreateNpmrcFile(_rootPath);
            PluginSdk.PrepareArea(_rootPath);
            PluginSdk.generateWebPlugin(_pluginName, _manifestPath, _rootPath);

            ConsoleLogger.LogSuccess("web part generated.");
        }
        catch (Exception err)
        {
            ConsoleLogger.Log($"Error creating web part: {err.Message}");
        }
    }

    private void CreateNpmrcFile(string folder)
    {
        var content = Resources.Templatenpmrc;
        var fileName = Path.Combine(folder, ".npmrc");
        File.WriteAllText(fileName, content);
    }

    public void RemoveUiSection()
    {
        try
        {
            var _manifest = JObject.Parse(File.ReadAllText(_manifestPath));
            _manifest["ui"] = new JObject();
            File.WriteAllText(_manifestPath, _manifest.ToString());
        }
        catch (Exception err)
        {
            ConsoleLogger.Log($"Error to remove ui section: {err.Message}");
        }
    }
}
