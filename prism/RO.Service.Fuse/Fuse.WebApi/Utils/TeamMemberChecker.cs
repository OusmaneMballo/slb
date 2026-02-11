using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Utils
{
    public static class TeamMemberChecker
    {
        public static bool isPluginMember(Plugin plugin, UserInfo user)
        {
            var isPluginMember = plugin.Team?.SingleOrDefault(tm => tm.Email == user.Email);
            var isAdmin = user.Roles.SingleOrDefault(r => r == WellKnownUserRoles.Admin);

            if (isPluginMember == null && isAdmin == null)
            {
                return false;
            }

            return true;
        }
    }
}
