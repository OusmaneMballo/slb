namespace Slb.Prism.RO.Service.Fuse.WebApi;

public static class WellKnownUserRoles
{
    public const string Reader = "fuse:reader";
    public const string Admin = "fuse:admin";
    public const string Business = "fuse:business-approvers";
    public const string Technical = "fuse:technical-approvers";
    public const string Store = "fuse:deployment-managers";
    public const string Dev = "fuse:contributors";
    public const string QA = "fuse:quality-assurance";

    public static string[] AllRoles = new string[]
    {
        Reader,
        Admin,
        Business,
        Technical,
        Store,
        Dev,
        QA
    };

    public static bool IsRoleValid(string role)
    {
        return AllRoles.Any(r => role == r);
    }
}
