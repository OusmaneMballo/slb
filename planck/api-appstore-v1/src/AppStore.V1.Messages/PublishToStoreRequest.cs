namespace Slb.Planck.Apis.AppStore.V1.Messages;

/// <summary>
/// Request to move a plugin to store to make it visible from DrillOps-Rig machines
/// </summary>
public class PublishToStoreRequest
{
    /// <summary>
    /// Id of the plugin
    /// </summary>
    /// 
    public string Id { get; set; }

    /// <summary>
    /// version of the plugin
    /// </summary>
    public string Version { get; set; }
};

