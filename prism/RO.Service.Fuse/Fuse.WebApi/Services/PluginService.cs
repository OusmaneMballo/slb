using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;
using System.Diagnostics.CodeAnalysis;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public class PluginService : IPluginService
{
    private readonly IRepository<Plugin> _repository;
    private readonly IUserService _userService;
    private readonly IApprovalService _approvalService;
    private readonly INotificationService _notificationService;
    private readonly IAuditLogService _auditLogService;

    public PluginService(
        IRepository<Plugin> repository,
        IUserService userService,
        IApprovalService approvalService,
        IAuditLogService auditLogService,
        INotificationService notificationService,
        ILogger<IPluginService> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _approvalService = approvalService ?? throw new ArgumentNullException(nameof(approvalService));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _auditLogService = auditLogService ?? throw new ArgumentNullException(nameof(auditLogService));
    }

    public Plugin[] GetPlugins()
    {
        var user = _userService.GetCurrentUserInfo();
        if (user.IsDeveloper())
        {
            return _repository.Query()
                .Where(x => x.PluginType != WellKnownPluginTypes.PluginPack &&
                            (x.CreatedBy.Email == user.Email || (x.Team != null && x.Team.Any(t => t.Roles != null && t.Email == user.Email))))
                .ToArray();
        }

        return _repository.Query().Where(p => p.PluginType != WellKnownPluginTypes.PluginPack).ToArray();
    }

    public Plugin[] GetPluginPacks()
    {
        var user = _userService.GetCurrentUserInfo();
        if (user.IsDeveloper())
        {
            return _repository.Query()
                .Where(x => x.PluginType == WellKnownPluginTypes.PluginPack &&
                            (x.CreatedBy.Email == user.Email || (x.Team != null && x.Team.Any(t => t.Roles != null && t.Email == user.Email))))
                .ToArray();
        }

        return _repository.Query().Where(p => p.PluginType == WellKnownPluginTypes.PluginPack).ToArray();
    }

    public async Task<Plugin> GetPluginAsync(string id, CancellationToken cancellationToken = default)
    {
        var plugin = await _repository.Get(id, cancellationToken);
        return plugin?.PluginType == WellKnownPluginTypes.PluginPack ? null : plugin;
    }

    public async Task<Plugin> GetPluginPackAsync(string id, CancellationToken cancellationToken = default)
    {
        var plugin = await _repository.Get(id, cancellationToken);
        return plugin?.PluginType != WellKnownPluginTypes.PluginPack ? null : plugin;
    }

    public Plugin GetPluginByExternalId(string pluginId)
        => _repository.Query().FirstOrDefault(p => p.PluginId == pluginId);

    public async Task<Plugin> PluginLookupAsync(string pluginId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pluginId, nameof(pluginId));
        pluginId = pluginId.ToLowerInvariant();

        return (await _repository.Get(pluginId, cancellationToken)) ?? GetPluginByExternalId(pluginId);
    }

    public async Task DeletePluginAsync(string id, CancellationToken cancellationToken = default)
    {
        var plugin = await _repository.Get(id, cancellationToken);
        if (plugin == null)
            return;

        if (!TeamMemberChecker.isPluginMember(plugin, _userService.GetCurrentUserInfo()))
        {
            throw new ProblemDetailsException("Current user is not a admin or in plugin team member");
        }
        await _repository.Delete(id, cancellationToken);
        await _auditLogService.Log(plugin, $"Plugin '{plugin.PluginId}' has been deleted.");
    }

    public async Task<Plugin> CreatePluginAsync([NotNull] Plugin plugin, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(plugin?.PluginId))
            throw new ProblemDetailsException($"{nameof(plugin.PluginId)} can not be null or empty");

        if (string.IsNullOrWhiteSpace(plugin.Name))
            throw new ProblemDetailsException($"{nameof(plugin.Name)} can not be null or empty");

        plugin.PluginId = plugin.PluginId.ToLowerInvariant();
        var exists = _repository.Query().Any(f => f.PluginId == plugin.PluginId);
        if (exists)
        {
            throw new ProblemDetailsException($"Plugin with same ID (\"{plugin.PluginId}\") already exists");
        }

        plugin.CreatedDate = DateTime.UtcNow;
        plugin.CreatedBy = _userService.GetCurrentUser();
        plugin = await _repository.Create(plugin, cancellationToken);
        await _auditLogService.Log(plugin, $"Plugin {plugin.PluginId} has been created.");
        return plugin;
    }

    public async Task<Plugin> UpdatePluginAsync([NotNull] Plugin plugin, string auditMessage = null, CancellationToken cancellationToken = default)
    {
        //todo: check plugin status, or whether it is lock?

        if (!TeamMemberChecker.isPluginMember(plugin, _userService.GetCurrentUserInfo()))
        {
            throw new ProblemDetailsException("Current user is not a admin or in plugin team member");
        }

        plugin.ModifiedDate = DateTime.UtcNow;
        plugin.ModifiedBy = _userService.GetCurrentUser();

        var result = await _repository.Update(plugin, cancellationToken);
        await _auditLogService.Log(plugin, string.IsNullOrWhiteSpace(auditMessage) ? "Plugin has been updated." : auditMessage);
        return result;
    }

    public async Task<Plugin> ResetPluginAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ProblemDetailsException($"{nameof(id)} can't be null or empty");
        }

        var plugin = await _repository.Get(id, cancellationToken) ?? throw new ProblemDetailsException($"Plugin with id={id} was not found");

        if (!TeamMemberChecker.isPluginMember(plugin, _userService.GetCurrentUserInfo()))
        {
            throw new ProblemDetailsException("Current user is not a admin or in plugin team member");
        }

        var logMessage = $"Plugin status has been changed form '{plugin.Status}' to '{WellKnownPluginRegistrationStatus.New}'.";
        object approvals = null;
        if (plugin.Approvals?.Any() == true)
        {
            approvals = plugin.Approvals;
            plugin.Approvals = new List<Approval>(0);
            logMessage += "\nAll approvals removed.";
        }

        plugin.Status = WellKnownPluginRegistrationStatus.New;
        plugin.ModifiedDate = DateTime.UtcNow;
        plugin.ModifiedBy = _userService.GetCurrentUser();
        plugin.SubmittedDate = null;
        plugin.SubmittedBy = null;

        plugin = await _repository.Update(plugin, cancellationToken);
        await _auditLogService.Log(plugin, logMessage, approvals);
        await _notificationService.SendPluginApprovalUpdated(plugin, WellKnownPluginRegistrationStatus.New);
        return plugin;
    }

    public async Task<Plugin> SubmitPluginForReviewAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ProblemDetailsException($"{nameof(id)} can't be null or empty");
        }

        var plugin = await _repository.Get(id, cancellationToken) ?? throw new ProblemDetailsException($"Plugin with id={id} was not found");

        if (!TeamMemberChecker.isPluginMember(plugin, _userService.GetCurrentUserInfo()))
        {
            throw new ProblemDetailsException("Current user is not a admin or in plugin team member");
        }

        var logMessage = $"Plugin status has been changed form '{plugin.Status}' to '{WellKnownPluginRegistrationStatus.PendingBusinessReview}'.";
        plugin.Status = WellKnownPluginRegistrationStatus.PendingBusinessReview;
        plugin.ModifiedDate = DateTime.UtcNow;
        plugin.SubmittedDate = plugin.ModifiedDate;
        plugin.ModifiedBy = _userService.GetCurrentUser();
        plugin.SubmittedBy = plugin.ModifiedBy;

        plugin = await _repository.Update(plugin, cancellationToken);
        await _auditLogService.Log(plugin, logMessage);
        await _notificationService.SendPluginApprovalUpdated(plugin, WellKnownPluginRegistrationStatus.PendingBusinessReview);
        return plugin;
    }

    public async Task<Comment> AddCommentAsync(string pluginId, string comment, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pluginId))
        {
            throw new ProblemDetailsException($"{nameof(pluginId)} can't be null");
        }
        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new ProblemDetailsException($"{nameof(comment)} is missing");
        }

        var plugin = await _repository.Get(pluginId, cancellationToken);
        if (plugin == null)
        {
            throw new ProblemDetailsException($"Plugin with id={pluginId} was not found");
        }

        var commentObj = new Comment()
        {
            CreatedDate = DateTime.UtcNow,
            User = _userService.GetCurrentUser(),
            Message = comment
        };

        plugin.Comments ??= new List<Comment>();
        plugin.Comments.Add(commentObj);
        await _repository.Update(plugin, cancellationToken);
        return commentObj;
    }

    public async Task<Approval> AddApprovalAsync(string pluginId, [NotNull] Approval approval, CancellationToken cancellationToken = default)
    {
        if (approval == null)
        {
            throw new ProblemDetailsException("Approval is missing");
        }

        var errors = _approvalService.Validate(approval, ApprovalFactory.CreatePluginApprovalConfiguration());
        if (errors.Count > 0)
        {
            throw new ValidationProblemDetailsException("Approval is invalid", errors);
        }

        if (string.IsNullOrWhiteSpace(pluginId))
        {
            throw new ProblemDetailsException($"{nameof(pluginId)} can't be null");
        }

        var plugin = await _repository.Get(pluginId, cancellationToken) ?? throw new ProblemDetailsException($"Plugin with id={pluginId} was not found");

        if (!TeamMemberChecker.isPluginMember(plugin, _userService.GetCurrentUserInfo()))
        {
            throw new ProblemDetailsException("Current user is not a admin or in plugin team member");
        }

        if (plugin.Status == WellKnownPluginRegistrationStatus.New)
        {
            throw new ProblemDetailsException("Plugin is not ready for review.");
        }

        approval.Date = DateTime.UtcNow;
        approval.User = _userService.GetCurrentUser();

        plugin.Approvals ??= new List<Approval>();

        var existed = plugin.Approvals.FirstOrDefault(a => ((a.User.Id == approval.User.Id) && (a.ApprovalType == approval.ApprovalType)));
        if (existed != null)
        {
            throw new ProblemDetailsException($"You already provided an approval for this role. It should be revoked before submitting a new one.");
        }

        plugin.Approvals.Add(approval);
        var statusChanged = RefreshPluginStatus(plugin);

        await _auditLogService.Log(plugin,
            $"{approval.ApprovalType} approval ('{approval.Action}') has been provided." + (statusChanged ? $"\nPlugin status changed to '{plugin.Status}'." : string.Empty), approval);
        await _repository.Update(plugin, cancellationToken);
        await _notificationService.SendPluginApprovalUpdated(plugin, plugin.Status);
        return approval;
    }

    public async Task RevokeApprovalAsync(string pluginId, string approvalId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(pluginId))
        {
            throw new ProblemDetailsException($"{nameof(pluginId)} can't be null or empty");
        }

        if (string.IsNullOrWhiteSpace(approvalId))
        {
            throw new ProblemDetailsException($"{nameof(approvalId)} can't be null or empty");
        }

        var plugin = await _repository.Get(pluginId, cancellationToken) ?? throw new ProblemDetailsException($"Plugin with id={pluginId} was not found");

        if (!TeamMemberChecker.isPluginMember(plugin, _userService.GetCurrentUserInfo()))
        {
            throw new ProblemDetailsException("Current user is not a admin or in plugin team member");
        }

        var approval = plugin.Approvals?.FirstOrDefault(a => a.Id == approvalId);
        if (approval == null)
            return;

        if (IsPluginLocked(plugin))
        {
            throw new ProblemDetailsException("Plugin is locked for modification");
        }

        plugin.Approvals.Remove(approval);
        var statusChanged = RefreshPluginStatus(plugin);

        await _auditLogService.Log(plugin, $"{approval.ApprovalType} approval has been revoked." + (statusChanged ? $"\nPlugin status changed to '{plugin.Status}'" : string.Empty), approval);
        await _repository.Update(plugin, cancellationToken);
        await _notificationService.SendPluginApprovalUpdated(plugin, plugin.Status);
    }

    private bool RefreshPluginStatus(Plugin plugin)
    {
        return StatusUpdater.RefreshPluginStatus(plugin, _userService.GetCurrentUser());
    }

    private static bool IsPluginLocked(Plugin plugin)
    {
        return plugin.Status == WellKnownPluginRegistrationStatus.Accepted;
    }

    public async Task<IEnumerable<TeamMember>> AddTeamMember(string pluginId, TeamMember member, CancellationToken cancellationToken = default)
    {
        member.Id = (member.Id ?? member.Email)?.ToLower();
        if (string.IsNullOrWhiteSpace(member?.Id))
            throw new ProblemDetailsException($"{nameof(member.Id)} can not be null or empty.");
        if (member.Roles?.Any() != true)
            throw new ProblemDetailsException($"{nameof(member.Roles)} are missing.");
        var invalid = member.Roles.FindAll(r => !WellKnownUserRoles.IsRoleValid(r));
        if (invalid.Any())
            throw new ProblemDetailsException($"Invalid role(s): {string.Join(',', invalid)}.");

        var plugin = await GetPluginAsync(pluginId, cancellationToken);
        if (plugin == null)
            throw new ProblemDetailsException($"Plugin with Id {pluginId} not found.");

        var auditMessage = $"{member.DisplayName} ({member.Id}) has been added to the Team.";
        plugin.Team ??= new List<TeamMember>();
        var exMember = plugin.Team.FirstOrDefault(m => String.Equals(m.Id, member.Id, StringComparison.InvariantCultureIgnoreCase));
        if (exMember == null)
        {
            plugin.Team.Add(member);
            plugin = await UpdatePluginAsync(plugin, auditMessage, cancellationToken);
            await _notificationService.SendPluginMemberAdded(plugin, member);
        }
        return plugin.Team;
    }

    public async Task<IEnumerable<TeamMember>> DeleteTeamMember(string pluginId, string userId, CancellationToken cancellationToken = default)
    {
        var plugin = await GetPluginAsync(pluginId, cancellationToken);
        if (plugin == null)
            throw new ProblemDetailsException($"Plugin with Id {pluginId} not found.");

        plugin.Team ??= new List<TeamMember>();
        var member = plugin.Team.FirstOrDefault(m => String.Equals(m.Id, userId, StringComparison.InvariantCultureIgnoreCase));
        if (member != null)
        {
            plugin.Team.Remove(member);
            plugin = await UpdatePluginAsync(plugin, $"{member.DisplayName} ({member.Id}) has been removed from the Team.", cancellationToken);
            await _notificationService.SendPluginMemberRemoved(plugin, member);
        }

        return plugin.Team;
    }

    public async Task<IEnumerable<TeamMember>> SubscribeToPluginNotification(string pluginId, string userId, bool subscribe, CancellationToken cancellationToken = default)
    {
        var plugin = await GetPluginAsync(pluginId, cancellationToken);

        if (plugin == null)
        {
            throw new ProblemDetailsException($"Plugin with Id {pluginId} not found.");
        }

        var member = plugin.Team?.FirstOrDefault(m => String.Equals(m.Id, userId, StringComparison.InvariantCultureIgnoreCase));
        if (member == null)
        {
            throw new ProblemDetailsException($"No team member found.");
        }

        plugin.Team.Remove(member);
        member.SubscribeToNotification = subscribe;
        plugin.Team.Add(member);
        await UpdatePluginAsync(plugin, $"{member.DisplayName} ({member.Id})" + (subscribe ? "subscribed" : "unsubscribed") + " to get a notification.", cancellationToken);
        return plugin.Team;
    }
}
