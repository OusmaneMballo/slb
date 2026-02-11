using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Utils;

public static class UserExtensions
{
    public static bool IsDeveloper(this UserInfo user)
    {
        return user?.Roles?.Length == 1 && user.Roles[0] == WellKnownUserRoles.Dev;
    }

    public static User User(this UserInfo user)
    {
        return new User
        {
            Id = user?.Id,
            DisplayName = user?.DisplayName,
            Surname = user?.Surname,
            GivenName = user?.GivenName,
            Email = user?.Email
        };
    }
}
