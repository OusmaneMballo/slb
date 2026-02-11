using Slb.Prism.RO.Service.Fuse.WebApi.BuilderExtensions;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Properties;
using System.Data;
using System.Text;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public class TemplateRepository : ITemplateRepository
{
    private const string TEXT = "#EMAIL_TEXT#";
    private const string ENV_MODE = "#ENV_MODE#";

    private readonly IConfiguration _configuration;
    private readonly ILogger _logger;

    public TemplateRepository(IConfiguration configuration, ILogger logger)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public string GetTemplateRequestAccess(User user, string[] roles)
    {
        var content = Resources.EmailRequestAccess;
        if (string.IsNullOrEmpty(content))
        {
            _logger.LogError("Unable to retrieve the email template");
            return string.Empty;
        }

        StringBuilder roleToText = new StringBuilder("<ul>");
        foreach (var role in roles)
        {
            roleToText.Append($"<li>{role}</li>");
        }
        roleToText.Append($"</ul>");
        string text = (roles.Length > 1) ? $"The user '{user.DisplayName}' ({user.Email}) would like to have these following roles:<br/>{roleToText}" : $"The user '{user.DisplayName}' ({user.Email}) would like to have the following role:<br/>{roleToText}";

        content = content.Replace(TEXT, text);

        return FinalizeContent(content);
    }

    public string GetTemplateUserCreated(User user)
    {
        var content = Resources.EmailRequestAccess;
        if (string.IsNullOrEmpty(content))
        {
            _logger.LogError("Unable to retrieve the email template");
            return string.Empty;
        }

        string text = $"'{user.DisplayName}' has been added to Fuse with the email: {user.Email}.";

        content = content.Replace(TEXT, text);

        return FinalizeContent(content);
    }

    public string GetTemplateAddUser(string pluginName, User user)
    {
        var content = Resources.EmailRequestAccess;
        if (string.IsNullOrEmpty(content))
        {
            _logger.LogError("Unable to retrieve the email template");
            return string.Empty;
        }

        string text = $"{user.DisplayName} has been added to the '{pluginName}' Plugin.";

        content = content.Replace(TEXT, text);

        return FinalizeContent(content);
    }

    public string GetTemplateRemoveUser(string pluginName, User user)
    {
        var content = Resources.EmailRequestAccess;
        if (string.IsNullOrEmpty(content))
        {
            _logger.LogError("Unable to retrieve the email template");
            return string.Empty;
        }

        string text = $"{user.DisplayName} has been removed from the '{pluginName}' Plugin.";

        content = content.Replace(TEXT, text);

        return FinalizeContent(content);
    }

    public string GetTemplateApprovalChange(string pluginName, string operation)
    {
        var content = Resources.EmailRequestAccess;
        if (string.IsNullOrEmpty(content))
        {
            _logger.LogError("Unable to retrieve the email template");
            return string.Empty;
        }

        string text = $"The plugin '{pluginName}' has been changed to {operation}.";

        content = content.Replace(TEXT, text);

        return FinalizeContent(content);
    }

    private string FinalizeContent(string content)
    {
        var env = _configuration.GetEnvironment();
        if (env == "intro")
        {
            return content.Replace(ENV_MODE, "(from INT)");
        }
        else if (env == "demoro")
        {
            return content.Replace(ENV_MODE, "(from DEMO)");
        }
        return content.Replace(ENV_MODE, string.Empty);
    }
}
