namespace Slb.Planck.Tools.PluginCli.Utilities;

internal class NamesHelper
{
    public static string BuildPluginId(string name)
    {
        var id = $"slb-{name}";
        return id.ToLower();
    }

    public static bool IsPluginIdSyntaxGood(string id)
    {
        id = id.ToLower();
        if (!id.StartsWith("slb-"))
        {
            return false;
        }
        return true;
    }
}
