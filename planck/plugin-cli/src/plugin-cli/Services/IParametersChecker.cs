
using Slb.Planck.Tools.PluginCli.Options;

namespace Slb.Planck.Tools.PluginCli.Services;

public interface IParametersChecker
{
    void CheckParameters(PluginFactoryParameters parameters);
}
