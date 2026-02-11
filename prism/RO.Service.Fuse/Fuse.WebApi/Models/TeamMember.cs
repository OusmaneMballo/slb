namespace Slb.Prism.RO.Service.Fuse.WebApi.Models
{
    public class TeamMember : User
    {
        public string CustomDesignation { get; set; }
        public bool SubscribeToNotification { get; set; } = true;
        public List<string> Roles { get; set; }
    }
}

