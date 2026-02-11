using System.Diagnostics;
using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Externals;

internal class ProcessRunnerOutputHandler
{
    private readonly bool _treatErrorAsNormal;

    public ProcessRunnerOutputHandler(bool treatErrorAsNormal)
    {
        _treatErrorAsNormal = treatErrorAsNormal;
    }

    public void StandardOutputHandler(object sender, DataReceivedEventArgs e)
    {
        if ((e != null) && !string.IsNullOrEmpty(e.Data))
        {
            ConsoleLogger.Log($"... {e.Data}");
        }
    }

    public void StandardErrorHandler(object sender, DataReceivedEventArgs e)
    {
        if ((e != null) && !string.IsNullOrEmpty(e.Data))
        {
            if (_treatErrorAsNormal)
            {
                ConsoleLogger.Log($"... {e.Data}");
            }
            else
            {
                ConsoleLogger.LogError($"... [Error] {e.Data}");
            }
        }
    }

}
