using Slb.Planck.Tools.PluginCli.Externals;
using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Services;

public class EnvironmentChecker: IEnvironmentChecker
{
    private static readonly string CHOCO_SOURCE = "https://us2204aartd.jfrog.io/artifactory/api/nuget/choco-dev-local";

    public bool CheckNetFramework()
    {
        var answer = DotNet.GetSDKs();
        var versions = GetSDKVersions(answer);

        foreach (var item in versions)
        {
            var result = VersionComparator.Compare(item, "6.0");
            if (result == 1 || result == 0)
                return true;
        }
        return false;
    }

    public static bool CheckChocoSources()
    {
        var answer = Choco.GetSources();
        if (!string.IsNullOrEmpty(answer))
        {
            var list = answer.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in list)
            {
                if (item.Contains(CHOCO_SOURCE, StringComparison.InvariantCultureIgnoreCase))
                    return true;
            }
        }
        return false;
    }

    private static IList<string> GetSDKVersions(string input)
    {
        var versions = new List<string>();
        if (!string.IsNullOrEmpty(input))
        {
            var list = input.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in list)
            {
                var x = ExtractVersionNumber(item);
                if (!string.IsNullOrEmpty(x))
                    versions.Add(x);
            }
        }
        return versions;
    }

    public static string ExtractVersionNumber(string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;

        var index = input.IndexOf(' ');
        if (index == -1)
            return string.Empty;
        var version = input.Substring(0, index);

        // Validate that the version string contains only digits and periods
        foreach (var c in version)
        {
            if (!char.IsDigit(c) && c != '.')
                return string.Empty;
        }

        return version;
    }

}
