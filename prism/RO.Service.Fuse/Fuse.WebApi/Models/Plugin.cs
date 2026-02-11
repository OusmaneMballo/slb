using Slb.Prism.RO.Service.Fuse.WebApi.DB;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Models;

public class Plugin : DbEntityBase
{
    public string PluginId { get; set; }

    public string PluginType { get; set; }

    public string[] Plugins { get; set; }

    public string Name { get; set; }

    public string Overview { get; set; }

    /// <summary>
    /// <see cref="WellKnownPluginRegistrationStatus"/>
    /// </summary>
    public string Status { get; set; }

    public string[] Platforms { get; set; }

    public DateTime ExpectedCompletionDate { get; set; }

    public string ProductChampion { get; set; }

    public string ProjectManager { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }

    public DateTime? SubmittedDate { get; set; }

    public User SubmittedBy { get; set; }

    public User CreatedBy { get; set; }

    public User ModifiedBy { get; set; }

    public string DloId { get; set; }

    public List<Approval> Approvals { get; set; }

    public List<Comment> Comments { get; set; }

    public List<TeamMember> Team { get; set; }

}

