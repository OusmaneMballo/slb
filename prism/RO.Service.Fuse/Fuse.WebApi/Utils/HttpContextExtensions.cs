using System.Security.Claims;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Utils;

public static class HttpContextExtensions
{
    public static UserInfo GetCurrentUserInfo(this HttpContext context)
    {
        var claimUser = context.User;

        if (claimUser == null || !claimUser.Identity.IsAuthenticated)
            return null;

        var userId = claimUser.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return null;

        var roles = new List<string>();
        var claimRoles = claimUser.Claims.Where(c => c.Type == ClaimTypes.Role);
        foreach (var role in claimRoles)
        {
            roles.Add(role.Value);
        }

        return new UserInfo
        {
            DisplayName = claimUser.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value,
            GivenName = claimUser.Claims.FirstOrDefault(c => c.Type == ClaimTypes.GivenName)?.Value,
            Surname = claimUser.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Surname)?.Value,
            Email = claimUser.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value,
            Roles = roles.ToArray()
        };
    }
}
