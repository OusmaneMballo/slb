
namespace Slb.Planck.Tools.PluginCli.Services;

public interface IPluginStructure
{
    string FindSolution(string path);

    string FindPluginProject(string path);

    string FindPluginPath(string path);

    bool IsDebugPath(string path);

    string BuildExtFolderName(string path);

    string GetPluginAssemblyName(string project);
}
