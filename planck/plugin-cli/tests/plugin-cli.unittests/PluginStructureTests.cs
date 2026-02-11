
using Xunit;

using Slb.Planck.Tools.PluginCli.Services;

namespace Slb.Planck.Tools.PluginCli.UnitTests;

public class PluginStructureTests
{
    private readonly IPluginStructure _pluginStructure = new PluginStructure(); 

    [Fact]
    public void BuildExtFolderName()
    {
        var path = "C:\\repos\\samples\\toto-plugin\\bin\\debug\\net6";
        Assert.Equal("C:\\repos\\samples\\toto-plugin\\bin\\debug\\plx", _pluginStructure.BuildExtFolderName(path));
    }

    [Fact]
    public void GetPluginAssemblyName()
    {
        var path = ".\\data\\foo.plugin-csproj.txt";
        Assert.Equal("Slb.Planck.Toto.Plugin", _pluginStructure.GetPluginAssemblyName(path));
    }
}
