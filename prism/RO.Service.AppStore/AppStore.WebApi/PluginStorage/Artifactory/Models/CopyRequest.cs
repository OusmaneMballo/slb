
namespace Slb.Prism.RO.Service.AppStore.WebApi.PluginStorage.Artifactory.Models;

public class CopyRequest
{
    /// <summary>
    /// source repository key
    /// </summary>
    public string repoKey { get; set; }

    /// <summary>
    /// relative path to repoKey of the plx
    /// </summary>
    public string path { get; set; }

    /// <summary>
    /// target repository key
    /// </summary>
    public string targetRepoKey { get; set; }

    /// <summary>
    /// Relative path to targetPath of the plx
    /// Should be identical to path
    /// </summary>
    public string targetPath { get; set; }

    /// <summary>
    /// Optional flag to perform a dry-run of the copy operation
    /// </summary>
    public bool? dryRun { get; set; }
}

