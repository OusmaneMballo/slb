using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Externals
{
    enum DotNetVersion
    {
        Unknown,
        Version6,
        GreaterThan6
    };

    internal static class DotNet
    {
        private static readonly string PROCESS = "dotnet";
        private static DotNetVersion s_version = DotNetVersion.Unknown;

        public static void BuildSolution(string slnPath, bool debugConfiguration)
        {
            if (debugConfiguration)
            {
                ProcessRunner.Run(PROCESS, $"build \"{slnPath}\" --force --nologo --configuration Debug");
            }
            else
            {
                ProcessRunner.Run(PROCESS, $"build \"{slnPath}\" --force --nologo --configuration Release");
            }
        }

        public static void PublishProject(string projectPath, string outputPath, bool debugConfiguration)
        {
            var config = debugConfiguration ? "debug" : "release";
            ProcessRunner.Run(PROCESS, $"publish \"{projectPath}\" -r win-x64 -c {config} --no-self-contained /p:DebugType=None /p:DebugSymbols=false -o {outputPath}");
        }

        public static void BuildProject(string slnPath)
        {
            ProcessRunner.Run(PROCESS, $"build \"{slnPath}\" --force --nologo --configuration Release");
        }

        public static string CheckTemplateInstalled(string template)
        {
            CheckDotnetVersion();
            if (s_version == DotNetVersion.Version6)
            {
                return ProcessRunner.RunCommand(PROCESS, $"new --list {template}");
            }
            return ProcessRunner.RunCommand(PROCESS, $"new list {template}");
        }

        public static void InstallPluginTemplate(string template)
        {
            CheckDotnetVersion();
            if (s_version == DotNetVersion.Version6)
            {
                ProcessRunner.Run(PROCESS, $"new --install {template}");
            }
            ProcessRunner.Run(PROCESS, $"new install {template}");
        }

        public static string GetSDKs()
        {
            return ProcessRunner.RunCommand(PROCESS, $"--list-sdks");
        }

        public static string GetTemplateLocalVersion(string templateName)
        {
            try
            {
                CheckDotnetVersion();

                string result;
                if (s_version == DotNetVersion.Version6)
                {
                    result = ProcessRunner.RunCommand(PROCESS, $"new --uninstall");
                }
                else
                {
                    result = DotNet.RunCommand("new uninstall", false);
                }

                if (!String.IsNullOrEmpty(result))
                {
                    var lines = result.Split(new string[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = 0; i < lines.Length; ++i)
                    {
                        var line = lines[i].Trim();
                        if (line == templateName)
                        {
                            return ExtractVersion(lines[i + 1].Trim());
                        }
                    }
                }
            }
            catch (Exception err)
            {
                ConsoleLogger.LogError($"Unable to find template '{templateName}': {err.Message}");
            }
            ConsoleLogger.LogError($"Unable to find template '{templateName}'");
            return string.Empty;
        }

        public static string RunCommand(string command, bool verbose = true)
        {
            if (verbose)
            {
                ConsoleLogger.LogWarning($">> CMD: {command}");
            }
            return ProcessRunner.RunCommand(PROCESS, command);
        }

        private static void CheckDotnetVersion()
        {
            if (s_version == DotNetVersion.Unknown)
            {
                string version = ProcessRunner.RunCommand(PROCESS, $"--version");
                version = version.Trim();
                if (version.StartsWith("6.0"))
                {
                    s_version = DotNetVersion.Version6;
                    return;
                }
                if (VersionComparator.Compare(version, "7.0.0") >= 0)
                {
                    s_version = DotNetVersion.GreaterThan6;
                    return;
                }
                throw new PluginCliException($"unsupported dotnet version detected ({version}). Must be 6.0 or greater");
            }
        }

        private static string ExtractVersion(string line)
        {
            const string root = "version:";
            line = line.ToLower();
            if (line.StartsWith(root))
            {
                return line.Substring(root.Length).Trim();
            }
            return line;
        }
    }
}
