using Slb.Prism.RO.Service.Fuse.WebApi.DB;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Models;

public class UserPreference : DbEntityBase
{
    public string UserId { get; set; }

    public string Theme { get; set; }

    public string Role { get; set; }

    public string[] FavoritePlugins { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? ModifiedDate { get; set; }
}
