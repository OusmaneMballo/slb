using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public interface IUserService
{
    User GetCurrentUser();

    UserInfo GetCurrentUserInfo();
}
