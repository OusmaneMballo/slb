using System.Text.RegularExpressions;

using Xunit;

using Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Artifactory;

namespace Slb.Prism.RO.Service.AppStore.UnitTests;

public class ArtifactFactoryTests
{
    [Fact]
    public void CreateCopyRequest()
    {
        var request = ArtifactoryFactory.CreateCopyRequest("pluginId", "version");
        Assert.NotNull(request);
        Assert.Equal(request.path, request.targetPath);
        Assert.Equal(ArtifactoryRepo.Dev, request.repoKey);
    }

    [Fact]
    public void GetCopyUrl()
    {
        const string id = "slb-automation-automate";
        const string version = "35.4.127";
        const string path = $"{id}/{id}-{version}.plx";

        var url = ArtifactoryFactory.GetCopyUrl(new Uri("https://jfrog"), id, version);
        var result = url.ToString();  
        
        Assert.NotEmpty(result);
        Assert.Equal(2, Regex.Matches(result, path).Count);
    }
}
