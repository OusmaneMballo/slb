using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public class UserInfoService : IUserInfoService
{
    private readonly IRepository<UserInfo> _repository;
    private readonly IUserService _userService;
    private readonly INotificationService _notificationService;
    private readonly ILogger<IUserInfoService> _logger;

    public UserInfoService(
        IRepository<UserInfo> userInfoRepository,
        IUserService userService,
        INotificationService notificationService,
        ILogger<IUserInfoService> logger)
    {
        _repository = userInfoRepository ?? throw new ArgumentNullException(nameof(userInfoRepository));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public IEnumerable<UserInfo> GetAll(CancellationToken cancellationToken = default)
    {
        return _repository.Query().ToArray();
    }

    public async Task<UserInfo> AddUser(UserInfo user, CancellationToken cancellationToken = default)
    {
        var exists = _repository.Query().FirstOrDefault(x => x.Email == user.Email);
        if (null != exists)
        {
            _logger.LogError($"User already exists: {user}");
            throw new ProblemDetailsException("User already exists");
        }

        var result = await _repository.Create(user, cancellationToken);
        _logger.LogInformation($"User {result.GivenName} has been created.");

        await _notificationService.SendUserCreated(user.User());
        return result;
    }

    public async Task<UserInfo> UpdateUser(UserInfo user, CancellationToken cancellationToken = default)
    {
        var exists = _repository.Query().FirstOrDefault(x => x.Email == user.Email);
        if (null == exists)
        {
            _logger.LogError($"User does not exist: {user}");
            throw new ProblemDetailsException("User does not exists");
        }
        exists.Roles = user.Roles;
        var result = await _repository.Update(exists, cancellationToken);
        _logger.LogInformation($"User {result.GivenName} has been updated.");
        return result;
    }

    public async Task DeleteUser(string email, CancellationToken cancellationToken = default)
    {
        var exists = _repository.Query().FirstOrDefault(x => x.Email == email);
        if (null == exists)
        {
            _logger.LogError($"User {email} does not exist");
            throw new ProblemDetailsException("User does not exists");
        }

        await _repository.Delete(exists.Id, cancellationToken);
        _logger.LogInformation($"User {email} has been deleted.");
    }

    public async Task<UserInfo> GetCurrentUser(CancellationToken cancellationToken = default)
    {
        // Get information in 2 steps to avoid data that may come from a cache used in UserService
        var user = _userService.GetCurrentUserInfo();
        if (null == user)
        {
            throw new ProblemDetailsException("Current User not found");
        }
        // is the user an admin in Delfi 
        bool isAdmin = user.Roles?.Any(x => x == WellKnownUserRoles.Admin) ?? false;

        var fuseUser = _repository.Query().FirstOrDefault(x => x.Email == user.Email);
        if (null == fuseUser)
        {
            //new unknown user make it a Reader except if he is a Delfi admin 
            string userRole = WellKnownUserRoles.Reader;
            if (!isAdmin)
            {
                _logger.LogInformation($"Unknown user `{user.Email}`. Assigning reader role.");
            }
            else
            {
                userRole = WellKnownUserRoles.Admin;
            }
            return new UserInfo()
            {
                GivenName = user.GivenName,
                Surname = user.Surname,
                DisplayName = user.DisplayName,
                Email = user.Email,
                Roles = new string[] { userRole }
            };
        }
        else
        {
            if (isAdmin)
            {
                if (fuseUser.Roles == null)
                {
                    fuseUser.Roles = new string[] { WellKnownUserRoles.Admin };
                }
                else if (!fuseUser.Roles.Contains(WellKnownUserRoles.Admin))
                {
                    fuseUser.Roles = fuseUser.Roles.Append(WellKnownUserRoles.Admin).ToArray();
                }
            }
        }

        return fuseUser;
    }
}
