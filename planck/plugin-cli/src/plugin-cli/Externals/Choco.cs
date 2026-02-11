
namespace Slb.Planck.Tools.PluginCli.Externals;

internal static class Choco
{
    private static readonly string PROCESS = "choco";

    public static string QueryVersion(string package, bool local = false)
    {
        var version = string.Empty;

        var result = ProcessRunner.RunCommand(PROCESS, $"info {package} " + (local ? " -l" : ""));
        if (!string.IsNullOrEmpty(result))
        {
            var lines = result.Split('\n');
            foreach (var line in lines)
            {
                if (!line.StartsWith(package)) continue;

                version = line.Substring(package.Length).Trim();
                break;
            }
        }
        return version;
    }

    public static string GetSources()
    {
        return ProcessRunner.RunCommand(PROCESS, "sources");
    }
}
