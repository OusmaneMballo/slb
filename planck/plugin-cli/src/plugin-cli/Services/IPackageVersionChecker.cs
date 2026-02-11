using Slb.Planck.Tools.PluginCli.Commands.Objects;

namespace Slb.Planck.Tools.PluginCli.Services;

public interface IPackageVersionChecker
{
    string CheckForNewVersion();

    string CheckVersions(string local, string online);

    void CheckPluginCli();

    bool IsTemplateInstalled(RDOption rd);

    void CheckPluginTemplateLocal(RDOption rd);

    void CheckPluginTemplateOnLine(RDOption rd);
}
