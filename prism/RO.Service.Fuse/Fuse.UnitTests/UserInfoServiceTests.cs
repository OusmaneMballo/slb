using Microsoft.Extensions.Logging;

using Xunit;
using Moq;

using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;
using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi;

namespace Slb.Prism.RO.Service.Fuse.UnitTests.Utilities;

public class UserInfoServiceTests
{
    private readonly IRepository<UserInfo> _inMemoryDB;
    private readonly Mock<ILogger<IUserInfoService>> _loggerMock;
    private readonly Mock<IUserService> _userServiceMock;
    private readonly Mock<INotificationService> _notificationServiceMock;

    private readonly IUserInfoService _userInfoService;

    public UserInfoServiceTests()
    {
        _inMemoryDB = new InMemoryDB<UserInfo>();
        _userServiceMock = new Mock<IUserService>();
        _notificationServiceMock = new Mock<INotificationService>();
        _loggerMock = new Mock<ILogger<IUserInfoService>>();

        _userInfoService = new UserInfoService(
            _inMemoryDB,
            _userServiceMock.Object,
            _notificationServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public void GetAll_WhenNoUser_EmptyList()
    {
        var users = _userInfoService.GetAll();
        Assert.Empty(users);
    }

    [Fact]
    public async Task AddUser()
    {
        var userInfo = new UserInfo
        {
            Email = "jfoo@slb.com"
        };
        var result = await _userInfoService.AddUser(userInfo);
        Assert.Equal(result, userInfo);
    }

    [Fact]
    public async Task DeleteUser()
    {
        _ = await _userInfoService.AddUser(new UserInfo
        {
            Email = "jfoo1@slb.com"
        });

        _ = await _userInfoService.AddUser(new UserInfo
        {
            Email = "jfoo2@slb.com"
        });
        var users = _userInfoService.GetAll();
        Assert.Equal(2, users.Count());

        await _userInfoService.DeleteUser("jfoo1@slb.com");
        users = _userInfoService.GetAll();
        Assert.Single(users);
    }

    [Fact]
    public async Task GetCurrentUser_NullCurrentUser()
    {
        _userServiceMock.Setup(m => m.GetCurrentUserInfo()).Returns(() => null);
        await Assert.ThrowsAsync<ProblemDetailsException>(async Task () => await _userInfoService.GetCurrentUser(new()));
    }

    [Fact]
    public async Task GetCurrentUser_UnkownUser()
    {
        var user = new UserInfo
        {
            Email = "jfoo@slb.com"
        };
        _userServiceMock.Setup(m => m.GetCurrentUserInfo()).Returns(user);

        var result = await _userInfoService.GetCurrentUser(new());
        Assert.Single(result.Roles);
        Assert.Equal(WellKnownUserRoles.Reader, result.Roles[0]);
    }

    [Fact]
    public async Task GetCurrentUser_UnkownAdminUser()
    {
        var user = new UserInfo
        {
            Email = "jfoo@slb.com",
            Roles = new[] { WellKnownUserRoles.Admin }
        };
        _userServiceMock.Setup(m => m.GetCurrentUserInfo()).Returns(user);

        var result = await _userInfoService.GetCurrentUser(new());
        Assert.Single(result.Roles);
        Assert.Equal(WellKnownUserRoles.Admin, result.Roles[0]);
    }

    [Fact]
    public async Task GetCurrentUser_AdminUserWithRoleLostInDB()
    {
        var user = new UserInfo
        {
            Email = "jfoo@slb.com",
            Roles = new[] { WellKnownUserRoles.Admin }
        };
        _userServiceMock.Setup(m => m.GetCurrentUserInfo()).Returns(user);

        await _inMemoryDB.Create(new UserInfo()
        {
            Email = "jfoo@slb.com",
            Roles = new[] { WellKnownUserRoles.Business, WellKnownUserRoles.Technical } // admin is lost
        });

        var result = await _userInfoService.GetCurrentUser(new());
        Assert.Contains(WellKnownUserRoles.Admin, result.Roles);
    }

    [Fact]
    public async Task GetCurrentUser_AdminUserWithNoRoleInDB()
    {
        var user = new UserInfo
        {
            Email = "jfoo@slb.com",
            Roles = new[] { WellKnownUserRoles.Admin }
        };
        _userServiceMock.Setup(m => m.GetCurrentUserInfo()).Returns(user);

        await _inMemoryDB.Create(new UserInfo()
        {
            Email = "jfoo@slb.com",
        });

        var result = await _userInfoService.GetCurrentUser(new());
        Assert.Contains(WellKnownUserRoles.Admin, result.Roles);
    }
}
