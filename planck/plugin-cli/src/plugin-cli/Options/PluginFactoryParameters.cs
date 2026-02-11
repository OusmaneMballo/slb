using Slb.Planck.Tools.PluginCli.Commands.Objects;
using Slb.Planck.Tools.PluginCli.Utilities;

namespace Slb.Planck.Tools.PluginCli.Options;

public class PluginFactoryParameters
{
    public string Name { get; }
    public string Location { get; }
    public string PluginId { get; }
    public int PortNb { get; }
    public bool NoFrontEnd { get; }
    public bool IncludeDatabaseOption { get; }
    public RDOption RdOption { get; }

    public PluginFactoryParameters(
        string name,
        string location,
        string pluginId,
        int portNb,
        bool noFrontend,
        bool includeDatabaseOption,
        RDOption rdOption)
    {
        Name = name;
        Location = FileUtility.BuildAbsolutePath(location);
        PluginId = pluginId;
        NoFrontEnd = noFrontend;
        PortNb = portNb;
        IncludeDatabaseOption = includeDatabaseOption;
        RdOption = rdOption;
    }
}
