using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Externals
{
    public static class PluginSdk
    {
        public static void Version()
        {
            ProcessRunner.RunNodeCommand($"plugin-sdk --version");
        }

        public static void PrepareArea(string webFolder)
        {
            ProcessRunner.RunNodeCommand($"npm i @sdo/create-plugin@latest", webFolder);
        }

        public static void generateWebPlugin(string projectName, string manifestPath, string webFolder)
        {
            ProcessRunner.RunNodeCommand($"npx @sdo/create-plugin@latest --projectName {projectName} --manifest={manifestPath} --installModulesOption=install-only --targetFolder web", webFolder);
        }
    }
}
