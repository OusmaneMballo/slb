using SendGrid;
using SendGrid.Helpers.Mail;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public class NotificationService : INotificationService
{
    const string EMAIL_TITLE = "DrillOps Fuse Notifications";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ITemplateRepository _templateRepository;
    private readonly ILogger<INotificationService> _logger;

    public NotificationService(
        IServiceScopeFactory scopeFactory,
        ITemplateRepository templateRepository,
        ILogger<INotificationService> logger)
    {
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _templateRepository = templateRepository ?? throw new ArgumentNullException(nameof(templateRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Response> SendRequestAccess(User user, string[] roles)
    {
        using var scope = _scopeFactory.CreateScope();
        var fuseAdmins = scope.ServiceProvider.GetRequiredService<IConfigResolver>().FuseAdministrators;

        string content = _templateRepository.GetTemplateRequestAccess(user, roles);
        string subject = "User requested access";
        var emails = EmailHelper.GetEmails(fuseAdmins);

        return await SendMessage(emails, subject, content);
    }

    public async Task<Response> SendUserCreated(User user)
    {
        string content = _templateRepository.GetTemplateUserCreated(user);
        string subject = "User created";
        var emails = EmailHelper.GetEmails(new string[] { user.Email });

        return await SendMessage(emails, subject, content);
    }

    public async Task<Response> SendPluginMemberAdded(Plugin plugin, User user)
    {
        string content = _templateRepository.GetTemplateAddUser(plugin.Name, user);
        string subject = "User Added to plugin";
        var emails = EmailHelper.GetPluginEmails(plugin, user);
        if (emails.Length == 0)
        {
            _logger.LogWarning($"No user to notify for plugin {plugin.Name}");
            return null;
        }

        return await SendMessage(emails, subject, content);
    }

    public async Task<Response> SendPluginMemberRemoved(Plugin plugin, User user)
    {
        string content = _templateRepository.GetTemplateRemoveUser(plugin.Name, user);
        string subject = "User removed from plugin";
        var emails = EmailHelper.GetPluginEmails(plugin, user);
        if (emails.Length == 0)
        {
            _logger.LogWarning($"No user to notify for plugin {plugin.Name}");
            return null;
        }

        return await SendMessage(emails, subject, content);
    }

    public async Task<Response> SendPluginApprovalUpdated(Plugin plugin, string operation)
    {
        string content = _templateRepository.GetTemplateApprovalChange(plugin.Name, operation);
        string subject = "Plugin status changed";
        var emails = EmailHelper.GetPluginEmails(plugin);
        if (emails.Length == 0)
        {
            _logger.LogWarning($"No user to notify for plugin {plugin.Name}");
            return null;
        }

        return await SendMessage(emails, subject, content);
    }

    private async Task<Response> SendMessage(EmailAddress[] usersTo, string subject, string content)
    {
        if(usersTo.Length == 0)
        {
            _logger.LogWarning("No user specified for email notification");
            return null;
        }

        using var scope = _scopeFactory.CreateScope();
        var FuseEmail = scope.ServiceProvider.GetRequiredService<IConfigResolver>().FuseEmail;
        var client = scope.ServiceProvider.GetRequiredService<ISendGridClient>();

        if (client == null)
        {
            _logger.LogError("Sendgrid client is not created");
            throw new ProblemDetailsException("Sendgrid client is not created");
        }

        var msg = new SendGridMessage()
        {
            From = new EmailAddress(FuseEmail, EMAIL_TITLE),
            Subject = subject
        };
        msg.AddContent(MimeType.Html, content);
        msg.AddTos(usersTo.ToList());
        var response = await client.SendEmailAsync(msg).ConfigureAwait(true);
        if (response.IsSuccessStatusCode)
        {
            _logger.LogInformation("Notification sent successfully");
        }
        else
        {
            _logger.LogError("Failed to send a notification");
        }
        return response;
    }
}
