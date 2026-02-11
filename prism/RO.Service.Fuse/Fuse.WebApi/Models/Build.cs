using Slb.Prism.RO.Service.Fuse.WebApi.DB;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Models;

public class Build : DbEntityBase
{
    public string PluginId { get; set; }
    public string Name { get; set; }
    public string Version { get; set; }
    public string ShortDescription { get; set; }
    public string FullDescription { get; set; }
    public string Icon { get; set; }
    public string[] DeploymentTargets { get; set; }
    public string[] Tags { get; set; }
    public string BuildId { get; set; }
    public string BuildNumber { get; set; }
    public string SourceBranch { get; set; }
    public string SourceVersion { get; set; }
    public string SourceVersionMessage { get; set; }
    public string Manifest { get; set; }
    public string CommitUrl { get; set; }
    public string BuildUrl { get; set; }
    public string PackageUrl { get; set; }
    public bool IsArchived { get; set; }
    public bool IsHidden { get; set; }

    /// <summary>
    /// <see cref="WellKnownBuildTypes"/>
    /// </summary>
    public string BuildType { get; set; } = WellKnownBuildTypes.New;

    /// <summary>
    /// <see cref="WellKnownReleaseStatus"/>
    /// </summary>
    public string ReleaseStatus { get; set; }

    public DateTime CreatedDate { get; set; }
    public User CreatedBy { get; set; }

    public User PromotedToReleaseBy { get; set; }
    public DateTime? PromotedToReleaseDate { get; set; }

    public User SubmittedForReviewBy { get; set; }
    public DateTime? SubmittedForReviewDate { get; set; }

    public User SubmittedToStoreBy { get; set; }
    public DateTime? SubmittedToStoreDate { get; set; }

    public DateTime? ModifiedDate { get; set; }
    public User ModifiedBy { get; set; }
    
    public List<Approval> Approvals { get; set; }
}
