using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Externals
{
    internal static class Npm
    {
     
        public static void Install(string webPath)
        {
            ConsoleLogger.Log($"Install web dependencies...");
            ProcessRunner.RunNodeCommand($"npm install", webPath);

        }

        public static void Build(string webPath)
        {
            ConsoleLogger.Log($"building web project...");
            ProcessRunner.RunNodeCommand($"npm run build:web-plugin:prod", webPath, true);
        }
    }
}
