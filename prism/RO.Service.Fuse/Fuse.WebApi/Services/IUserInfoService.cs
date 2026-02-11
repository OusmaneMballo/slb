using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public interface IUserInfoService
{
    Task<UserInfo> GetCurrentUser(CancellationToken cancellationToken = default);
        
    IEnumerable<UserInfo> GetAll(CancellationToken cancellationToken = default);

    Task<UserInfo> AddUser(UserInfo user, CancellationToken cancellationToken = default);

    Task<UserInfo> UpdateUser(UserInfo user, CancellationToken cancellationToken = default);

    Task DeleteUser(string email, CancellationToken cancellationToken = default);
}
