namespace Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Artifactory;

internal static class ArtifactoryRepo
{
    public const string Prod = "plugin-store-dev"; //"plugin-store-1";
    public const string Dev = "extensions";
}

internal static class Sources
{
    public const string Prod = "prod";
    public const string Dev = "dev";
}

internal class ArtifactoryQueryResponse
{
    public List<PackageData> Results { get; set; }
}

internal class PackageData
{
    public string Repo { get; set; }
    public string Path { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public string Size { get; set; }
    public string Created { get; set; }
    public string CreatedBy { get; set; }
    public string Modified { get; set; }
    public string ModifiedBy { get; set; }
    public string Updated { get; set; }
    public Prop[] Properties { get; set; }
}

internal class Prop
{
    public string Key { get; set; }
    public string Value { get; set; }
}
