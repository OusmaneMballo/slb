using SendGrid.Helpers.Mail;

using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Utils;

public static class EmailHelper
{
    public static EmailAddress[] GetEmailsFromUsers(User[] users)
    {
        var result = new List<EmailAddress>();

        if (users != null)
        {
            result.AddRange(users.Select(u =>
            {
                return new EmailAddress(u.Email);
            }).ToArray());
        }

        return result.Distinct().ToArray();
    }

    public static EmailAddress[] GetEmails(string[] emails)
    {
        var result = new List<EmailAddress>();

        if (emails != null)
        {
            result.AddRange(emails.Select(u =>
            {
                return new EmailAddress(u);
            }).ToArray());
        }

        return result.Distinct().ToArray();
    }

    public static EmailAddress[] GetPluginEmails(Plugin plugin, User user)
    {
        var result = new List<EmailAddress>();
        result.AddRange(GetPluginEmails(plugin));
        result.Add(new EmailAddress(user.Email));
        return result.Distinct().ToArray();
    }

    public static EmailAddress[] GetPluginEmails(Plugin plugin)
    {
        var result = new List<EmailAddress>();

        if (plugin?.Team != null)
        {
            var teamSubscribed = plugin.Team.Where(t => t.SubscribeToNotification);
            result.AddRange(teamSubscribed.Select(u =>
            {
                return new EmailAddress(u.Email);
            }).ToArray());

        }
        return result.Distinct().ToArray();
    }
}
