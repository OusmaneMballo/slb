namespace Slb.Prism.RO.Service.Fuse.WebApi.Models;

public class PendingBuild
{
    public string PluginId { get; set; }
    public string PluginName { get; set; }
    public AttentionRequiredBuilds[] Builds { get; set; }

}

public class AttentionRequiredBuilds
{
    public string BuildId { get; set; }
    public string BuildName { get; set; }
    public string BuildVersion { get; set; }

}
