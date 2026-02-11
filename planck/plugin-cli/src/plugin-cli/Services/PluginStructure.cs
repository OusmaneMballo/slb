
using System.Xml;

using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Services;

public class PluginStructure : IPluginStructure
{
    public string FindPluginPath(string path)
    {
        int index = path.IndexOf("src");
        if (index == -1)
        {
            return string.Empty;
        }
        var result = $"{path.Substring(0, index)}";
        if (string.IsNullOrEmpty(FindSolution(result)))
        {
            return string.Empty;
        }
        return result;
    }

    public string FindSolution(string path)
    {
        var files = Directory.GetFiles(path, "*.sln", SearchOption.AllDirectories);
        if (files.Length == 0)
        {
            return string.Empty;
        }
        return files[0];
    }

    public string FindPluginProject(string path)
    {
        var files = Directory.GetFiles(path, "*.Plugin.csproj", SearchOption.AllDirectories);
        if (files.Length == 0)
        {
            return string.Empty;
        }
        return files[0];
    }

    public bool IsDebugPath(string path)
    {
        path = path.ToLower();
        return path.Contains("bin\\debug");
    }

    public string BuildExtFolderName(string path)
    {
        return Path.GetFullPath(Path.Join(path, "..", "plx"));
    }

    public string GetPluginAssemblyName(string project)
    {
        try
        {
            XmlDocument xmldoc = new XmlDocument();
            xmldoc.Load(project);

            XmlNamespaceManager mgr = new XmlNamespaceManager(xmldoc.NameTable);
            mgr.AddNamespace("msbuild", "http://schemas.microsoft.com/developer/msbuild/2003");

            XmlNodeList nodes = xmldoc.GetElementsByTagName("AssemblyName");
            if (nodes.Count > 0)
            {
                return nodes[0]?.InnerText ?? string.Empty;
            }
        }
        catch (Exception ex)
        {
            throw new PluginCliException($"Error reading project file: {project}: {ex.Message}");
        }
        return string.Empty;
    }
}
