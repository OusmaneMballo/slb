
using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public interface ITemplateRepository
{

    string GetTemplateRequestAccess(User user, string[] roles);

    string GetTemplateUserCreated(User user);

    string GetTemplateAddUser(string pluginName, User user);

    string GetTemplateRemoveUser(string pluginName, User user);

    string GetTemplateApprovalChange(string pluginName, string operation);
}
