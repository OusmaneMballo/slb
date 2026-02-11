using Slb.Prism.RO.Service.Fuse.WebApi.DB;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Models;

public class Role : DbEntityBase
{
    public string RoleType { get; set; }
    public List<string> Users { get; set; }

    public Role(string id, string type)
    {
        Id = id;
        RoleType = type;
    }
}

