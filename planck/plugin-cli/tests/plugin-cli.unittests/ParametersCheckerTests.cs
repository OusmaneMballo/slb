using Xunit;

using Slb.Planck.Tools.PluginCli.Services;
using Slb.Planck.Tools.PluginCli.Options;
using Slb.Planck.Tools.PluginCli.Utilities;
using Slb.Planck.Tools.PluginCli.Commands.Objects;

namespace Slb.Planck.Tools.PluginCli.UnitTests;

public class ParametersCheckerTests
{
    private readonly IParametersChecker _parametersChecker = new ParametersChecker();

    [Fact]
    public void CheckName_Bad()
    {
        var parameters = new PluginFactoryParameters("", "C:\\foo", "slb-id", 12321, false, false, RDOption.master);
        Assert.Throws<PluginCliException>(() => _parametersChecker.CheckParameters(parameters));

        parameters = new PluginFactoryParameters("Foo.Plugin", "C:\\foo", "slb-id", 12321, false, false, RDOption.master);
        Assert.Throws<PluginCliException>(() => _parametersChecker.CheckParameters(parameters));
    }

    [Fact]
    public void CheckName_Ok()
    {
        var exception = Record.Exception(() => new PluginFactoryParameters("MyPlugin", "C:\\foo", "slb-id", 12321, false, false, RDOption.master));
        Assert.Null(exception);
    }

    [Fact]
    public void CheckPort_Bad()
    {
        var parameters = new PluginFactoryParameters("foo", "C:\\foo", "slb-id", -1, false, false, RDOption.master);
        Assert.Throws<PluginCliException>(() => _parametersChecker.CheckParameters(parameters));

        parameters = new PluginFactoryParameters("foo", "C:\\foo", "slb-id", 70000, false, false, RDOption.master);
        Assert.Throws<PluginCliException>(() => _parametersChecker.CheckParameters(parameters));
    }


    [Fact]
    public void CheckPort_Ok()
    {
        var exception = Record.Exception(() => new PluginFactoryParameters("foo", "C:\\foo", "slb-id", 12321, false, false, RDOption.master));
        Assert.Null(exception);
    }
}
