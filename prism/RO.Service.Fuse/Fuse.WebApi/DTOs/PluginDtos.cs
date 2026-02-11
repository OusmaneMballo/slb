using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.DTOs
{

    public class Plugin
    {
        public string Id { get; set; }

        public string PluginId { get; set; }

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

    public class PluginRegistration
    {
        public string Id { get; set; }

        public string PluginId { get; set; }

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

        public User CreatedBy { get; set; }

        public User ModifiedBy { get; set; }

        public string DloId { get; set; }

    }

    public class PluginRegistrationCreate : PluginRegistrationEdit
    {
        public string PluginId { get; set; }
    }

    public class PluginRegistrationEdit
    {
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

        public string DloId { get; set; }
    }


}
