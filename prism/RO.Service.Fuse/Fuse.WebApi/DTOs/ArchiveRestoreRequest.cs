namespace Slb.Prism.RO.Service.Fuse.WebApi;

public class ArchiveRestoreRequest
{
    /// <summary>
    /// List of build ids to archive/restore
    /// </summary>
    public string[] ids { get; set; }
    /// <summary>
    /// True to archive, false to restore
    /// </summary>
    public bool isArchived { get; set; }
}
