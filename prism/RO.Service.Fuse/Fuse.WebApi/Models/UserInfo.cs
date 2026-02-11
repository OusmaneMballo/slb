using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using System.Text.Json.Serialization;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Models;

public class UserInfo : DbEntityBase
{
    [JsonPropertyName("given_name")]
    public string GivenName { get; set; }

    [JsonPropertyName("family_name")]
    public string Surname { get; set; }

    [JsonPropertyName("name")]
    public string DisplayName { get; set; }

    [JsonPropertyName("email")]
    public string Email { get; set; }

    [JsonIgnore]
    public string[] Roles { get; set; }
}
