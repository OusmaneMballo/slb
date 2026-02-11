using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public interface IPluginService
{
    Plugin[] GetPlugins();
    Plugin[] GetPluginPacks();
    Plugin GetPluginByExternalId(string pluginId);
    Task<Plugin> PluginLookupAsync(string pluginId, CancellationToken cancellationToken = default);

    Task<Plugin> GetPluginAsync(string id, CancellationToken cancellationToken = default);
    Task<Plugin> GetPluginPackAsync(string id, CancellationToken cancellationToken = default);

    Task DeletePluginAsync(string id, CancellationToken cancellationToken = default);
    Task<Plugin> CreatePluginAsync(Plugin plugin, CancellationToken cancellationToken = default);
    Task<Plugin> UpdatePluginAsync(Plugin plugin, string auditMessage = null, CancellationToken cancellationToken = default);

    Task<Plugin> ResetPluginAsync(string id, CancellationToken cancellationToken = default);
    Task<Plugin> SubmitPluginForReviewAsync(string id, CancellationToken cancellationToken = default);

    Task<Comment> AddCommentAsync(string pluginId, string comment, CancellationToken cancellationToken = default);

    Task<Approval> AddApprovalAsync(string pluginId, Approval approval, CancellationToken cancellationToken = default);
    Task RevokeApprovalAsync(string pluginId, string approvalId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TeamMember>> AddTeamMember(string pluginId, TeamMember member, CancellationToken cancellationToken = default);
    Task<IEnumerable<TeamMember>> DeleteTeamMember(string pluginId, string userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<TeamMember>> SubscribeToPluginNotification(string pluginId, string userId, bool subscribe, CancellationToken cancellationToken = default);
}
