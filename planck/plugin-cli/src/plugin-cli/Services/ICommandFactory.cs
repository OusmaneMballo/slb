using System.CommandLine;

namespace Slb.Planck.Tools.PluginCli.Services
{
    public interface ICommandFactory
    {
        RootCommand CreateCommands();
    }
}
