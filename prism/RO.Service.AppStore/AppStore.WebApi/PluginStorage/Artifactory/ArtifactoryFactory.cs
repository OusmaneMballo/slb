using Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Artifactory.Models;

namespace Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Artifactory;

internal static class ArtifactoryFactory
{
    public static CopyRequest CreateCopyRequest(string pluginId, string version)
    {
        string pluginPath = $"{pluginId}/{pluginId}-{version}.plx";

        return new CopyRequest
        {
            repoKey = ArtifactoryRepo.Dev,
            path = pluginPath,
            targetRepoKey = "plugin-store-dev", // temporary target repo for tests
            targetPath = pluginPath
        };
    }

    public static Uri GetCopyUrl(Uri baseUrl, string pluginId, string version)
    {
        string pluginPath = $"{pluginId}/{pluginId}-{version}.plx";
        const string source = ArtifactoryRepo.Dev;
        const string target = ArtifactoryRepo.Prod;
        var apiURl = $"api/copy/{source}/{pluginPath}?to=/{target}/{pluginPath}";
        return new Uri(baseUrl, apiURl);
    }

    public static Uri GetMoveUrl(Uri baseUrl, string pluginId, string version, bool isHidden)
    {
        string pluginPath = $"{pluginId}/{pluginId}-{version}.plx";
        string source = (isHidden) ? ArtifactoryRepo.Prod : ArtifactoryRepo.Dev;
        string target = (isHidden) ? ArtifactoryRepo.Dev : ArtifactoryRepo.Prod;
        var apiURl = $"api/move/{source}/{pluginPath}?to=/{target}/{pluginPath}";
        return new Uri(baseUrl, apiURl);
    }
}



