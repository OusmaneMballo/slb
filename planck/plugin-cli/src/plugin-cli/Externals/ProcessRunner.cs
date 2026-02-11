using System.CommandLine;
using System.Diagnostics;
using System.Text;
using System.Xml.Linq;
using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Externals
{
    internal static class ProcessRunner
    {
        public static void Run(string name, string args)
        {
            try
            {
                ConsoleLogger.LogWarning($">> {name} {args}");
                var process = CreateProcess(name, args);

                if (process != null)
                {
                    process.Start();
                    ConsoleLogger.Log(process.StandardOutput.ReadToEnd());
                    ConsoleLogger.LogError(process.StandardError.ReadToEnd());

                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        throw new PluginCliException($"{name} has failed with code {process.ExitCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                ConsoleLogger.LogError(ex.Message);
            }
        }

        public static string RunCommand(string command, string args, string? workingDirectory = null, bool wait = true)
        {
            var process = CreateProcess(command, args, workingDirectory, wait);
            var outputBuilder = new StringBuilder().AppendLine();

            process.OutputDataReceived += (sender, e) => outputBuilder.AppendLine(e.Data);
            process.ErrorDataReceived += (sender, e) => { if (!string.IsNullOrWhiteSpace(e.Data)) outputBuilder.AppendLine($"[Error] {e.Data}"); };
            try
            {
                process.Start();
                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                if (wait)
                {
                    process.WaitForExit();
                }

                process.CancelOutputRead();
                process.CancelErrorRead();

                process.Close();
            }
            catch (Exception ex)
            {
                outputBuilder = outputBuilder.AppendLine("ERROR:").AppendLine(ex.ToString());
            }

            return outputBuilder.ToString();
        }

        public static void RunNodeCommand(string command, string workingDirectory = "", bool treatErrorAsNormal = false)
        {
            var processStartInfo = new ProcessStartInfo();
            processStartInfo.RedirectStandardInput = true;
            processStartInfo.RedirectStandardOutput = true;
            processStartInfo.RedirectStandardError = true;
            processStartInfo.WorkingDirectory = workingDirectory;
            processStartInfo.FileName = Path.Combine(Environment.SystemDirectory, "cmd.exe");
            processStartInfo.UseShellExecute = false;

            try
            {
                ConsoleLogger.LogWarning($">> CMD: {command}");

                var outputHandler = new ProcessRunnerOutputHandler(treatErrorAsNormal);

                var process = Process.Start(processStartInfo);

                process!.OutputDataReceived += (sender, e) => outputHandler.StandardOutputHandler(sender, e);
                process.ErrorDataReceived += (sender, e) => outputHandler.StandardErrorHandler(sender, e);

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                // need to pipe with exit command to stop the prompt we launch
                process.StandardInput.WriteLine($"{command} & exit");
                process.WaitForExit();

                process.CancelErrorRead();
                process.CancelOutputRead();
            }
            catch (Exception ex)
            {
                ConsoleLogger.LogError($"ERROR: {ex.Message}");
            }
        }

        private static Process CreateProcess(string command, string args, string? workingDirectory = null, bool wait = true)
        {
            var processStartInfo = new ProcessStartInfo(command, args)
            {
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                UseShellExecute = false,
                Arguments = args,
                WorkingDirectory = workingDirectory
            };

            var process = new Process { StartInfo = processStartInfo, EnableRaisingEvents = true };

            return process;
        }
    }
}
