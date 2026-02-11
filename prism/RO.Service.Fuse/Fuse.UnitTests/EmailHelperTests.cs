using Xunit;

using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class EmailHelperTests
{
    [Fact]
    public void GetEmailsFromUsers_NullOrEmpty()
    {
        Assert.Empty(EmailHelper.GetEmailsFromUsers(null));
        Assert.Empty(EmailHelper.GetEmailsFromUsers(new User[] { }));
    }

    [Fact]
    public void GetEmailsFromUsers()
    {
        var users = new User[] {
            new User { Email = "foo1@toto.com" },
            new User { Email = "foo2@toto.com" },
        };

        var result = EmailHelper.GetEmailsFromUsers(users);

        Assert.NotEmpty(result);
        Assert.Equal(2, result.Length);
    }

    [Fact]
    public void GetEmailsFromUsersNoDuplication()
    {
        var users = new User[] {
            new User { Email = "foo1@toto.com" },
            new User { Email = "foo1@toto.com" },
        };

        var result = EmailHelper.GetEmailsFromUsers(users);

        Assert.Single(result);
    }

    [Fact]
    public void GetPluginEmails()
    {
        var user = new User { Email = "john@gmail.com" };
        var members = new List<TeamMember>() { new TeamMember() { Email = "foo@gmail.com" } };

        Plugin plugin = new Plugin { Team = members };

        var result = EmailHelper.GetPluginEmails(plugin, user);
        Assert.NotEmpty(result);
        Assert.Equal(2, result.Length);
    }
}
