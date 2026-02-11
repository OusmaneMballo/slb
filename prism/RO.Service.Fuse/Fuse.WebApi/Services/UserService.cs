using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public class UserService : IUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserService(IHttpContextAccessor httpContextAccessor) => _httpContextAccessor = httpContextAccessor;

    public UserInfo GetCurrentUserInfo() => _httpContextAccessor.HttpContext?.GetCurrentUserInfo();

    public User GetCurrentUser() => GetCurrentUserInfo().User();
}
