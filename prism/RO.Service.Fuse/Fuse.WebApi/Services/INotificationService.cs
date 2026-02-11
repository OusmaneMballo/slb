using SendGrid;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public interface INotificationService
{

    public Task<Response> SendRequestAccess(User user, string[] roles);

    public Task<Response> SendUserCreated(User user);

    public Task<Response> SendPluginMemberAdded(Plugin plugin, User user);

    public Task<Response> SendPluginMemberRemoved(Plugin plugin, User user);

    public Task<Response> SendPluginApprovalUpdated(Plugin plugin, string operation);
}
