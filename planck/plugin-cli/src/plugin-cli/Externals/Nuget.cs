namespace Slb.Planck.Tools.PluginCli.Externals
{
    internal static class Nuget
    {
        public static readonly string PROCESS = "nuget";

        public static string Search(string package)
        {

            var result = ProcessRunner.RunCommand(PROCESS, $"list -IncludeDelisted {package}");
            var tab = result.Split(' ');
            if(tab.Length > 0 )
            {
                var version = tab[tab.Length - 1].Trim();
                return string.IsNullOrEmpty(version) ? "0.0.0" : version;
            }

            return "0.0.0";
        }
    }
}
