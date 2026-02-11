using Moq;
using Xunit;

using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;
using Microsoft.Extensions.Logging;
using Slb.Prism.RO.Service.Fuse.WebApi;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class PluginServiceTests
{
    private Mock<IRepository<Plugin>> _repository;
    private readonly Mock<IUserService> _userService;
    private readonly Mock<IAuditLogService> _auditLogService;
    private readonly Mock<INotificationService> _notificationService;
    private readonly Mock<ILogger<IPluginService>> _logger;

    private readonly ApprovalService _approvalService;
    private readonly PluginService _pluginService;

    public PluginServiceTests()
    {
        _repository = new Mock<IRepository<Plugin>>();
        _userService = new Mock<IUserService>();
        _approvalService = new ApprovalService();
        _auditLogService = new Mock<IAuditLogService>();
        _notificationService = new Mock<INotificationService>();
        _logger = new Mock<ILogger<IPluginService>>();

        _pluginService = new PluginService(
            _repository.Object,
            _userService.Object,
            _approvalService,
            _auditLogService.Object,
            _notificationService.Object,
            _logger.Object);
    }

    [Fact]
    public async Task CheckIfCurrentUserIsPluginTeamMember()
    {
        const string pluginId = "123";

        var user = new TeamMember() { DisplayName = "Foo", Email = "foo@slb.com" };
        var CurrentUserTechnical = new UserInfo()
        {
            Id = "foo@slb.com",
            Email = "foo@slb.com",
            DisplayName = "Foo",
            Roles = new string[] { WellKnownUserRoles.Technical }
        };
        var plugins = new List<Plugin>
        {
            new Plugin { Id = pluginId, Name = "Plugin 2", Status = WellKnownPluginRegistrationStatus.PendingBusinessReview, Team = new List<TeamMember>{ user} }
        };

        var approval = new Approval()
        {
            ApprovalType = WellKnownPluginApprovalType.Business,
            Action = WellKnownApprovalActionType.Accepted,
            Comment = "nice plugin idea"
        };

        _repository.Setup(m => m.Get(It.Is<string>(x => x == pluginId), It.IsAny<CancellationToken>())).ReturnsAsync(plugins.FirstOrDefault(x => x.Id == pluginId));

        _userService.Setup(m => m.GetCurrentUser()).Returns(new User() { DisplayName = "Foo", Email = "foo@slb.com" });
        _userService.Setup(m => m.GetCurrentUserInfo()).Returns(CurrentUserTechnical);

        var result = await _pluginService.AddApprovalAsync(pluginId, approval, new());

        Assert.Equal(WellKnownApprovalActionType.Accepted, result.Action);
        Assert.Equal("Foo", result.User.DisplayName);
    }

    [Fact]
    public async Task AddApproval_HappyPath()
    {
        const string pluginId = "123";

        var user = new TeamMember() { DisplayName = "Foo", Email = "Foo@slb.com" };
        var userInfo = new UserInfo()
        {
            Id = "abc@abc.com",
            Email = "abc@abc.com",
            DisplayName = "Test",
            Roles = new string[] { WellKnownUserRoles.Admin }
        };
        var plugins = new List<Plugin>
        {
            new Plugin { Id = "1", Name = "Plugin 1" },
            new Plugin { Id = pluginId, Name = "Plugin 2", Status = WellKnownPluginRegistrationStatus.PendingBusinessReview, Team = new List<TeamMember>{ user} }
        };

        var approval = new Approval()
        {
            ApprovalType = WellKnownPluginApprovalType.Business,
            Action = WellKnownApprovalActionType.Accepted,
            Comment = "nice plugin idea"
        };

        _repository.Setup(m => m.Get(It.Is<string>(x => x == pluginId), It.IsAny<CancellationToken>())).ReturnsAsync(plugins.FirstOrDefault(x => x.Id == pluginId));

        _userService.Setup(m => m.GetCurrentUser()).Returns(new User() { DisplayName = "Foo", Email = "Foo@slb.com" });
        _userService.Setup(m => m.GetCurrentUserInfo()).Returns(userInfo);

        var result = await _pluginService.AddApprovalAsync(pluginId, approval, new());

        Assert.Equal(WellKnownApprovalActionType.Accepted, result.Action);
        Assert.Equal("Foo", result.User.DisplayName);
    }

    [Fact]
    public void Get_Plugins_Contributor_Creator()
    {

        var user = new UserInfo()
        {
            Id = "abc@abc.com",
            Email = "abc@abc.com",
            DisplayName = "Test",
            Roles = new string[] { WellKnownUserRoles.Dev }
        };
        _userService.Setup(m => m.GetCurrentUserInfo()).Returns(user);

        var plugins = new List<Plugin>
        {
            new Plugin {
                Id = "1",
                Name = "Plugin 1",
                CreatedBy = new User() {
                    Id = "abc@abc.com",
                    Email = "abc@abc.com",
                    DisplayName = "Test",
                }
            },
            new Plugin {
                Id = "2",
                Name = "Plugin 2",
                CreatedBy = new User() {
                    Id = "abc2@abc.com",
                    Email = "abc2@abc.com",
                    DisplayName = "Test 2",
                }
            }
        };

        _repository.Setup(m => m.Query()).Returns(plugins.AsQueryable());


        var result = _pluginService.GetPlugins();

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("1", result[0].Id);
    }

    [Fact]
    public void Get_Plugins_Non_Contributor()
    {

        var user = new UserInfo()
        {
            Id = "abc@abc.com",
            Email = "abc@abc.com",
            DisplayName = "Test",
            Roles = new string[] { WellKnownUserRoles.Business, WellKnownUserRoles.Dev }
        };
        _userService.Setup(m => m.GetCurrentUserInfo()).Returns(user);

        var plugins = new List<Plugin>
        {
            new Plugin {
                Id = "1",
                Name = "Plugin 1",
                CreatedBy = new User() {
                    Id = "abc2@abc.com",
                    Email = "abc2@abc.com",
                    DisplayName = "Test 2",
                }
            },
            new Plugin {
                Id = "2",
                Name = "Plugin 2",
                CreatedBy = new User() {
                    Id = "abc3@abc3.com",
                    Email = "abc3@abc3.com",
                    DisplayName = "Test 3",
                }
            },
        };

        _repository.Setup(m => m.Query()).Returns(plugins.AsQueryable());


        var result = _pluginService.GetPlugins();

        Assert.NotNull(result);
        Assert.Equal(2, result.Length);
        Assert.Equal("1", result[0].Id);
    }

    [Fact]
    public void Get_Plugins_Contributor_Team_Member()
    {

        var user = new UserInfo()
        {
            Id = "abc@abc.com",
            Email = "abc@abc.com",
            DisplayName = "Test",
            Roles = new string[] { WellKnownUserRoles.Dev }
        };
        _userService.Setup(m => m.GetCurrentUserInfo()).Returns(user);

        var plugins = new List<Plugin>
        {
            new Plugin {
                Id = "1",
                Name = "Plugin 1",
                CreatedBy = new User() {
                    Id = "efg@efg.com",
                    Email = "efg@efg.com",
                    DisplayName = "Test 2",
                }
            },
            new Plugin {
                Id = "2",
                Name = "Plugin 2",
                CreatedBy = new User() {
                    Id = "abc2@abc.com",
                    Email = "abc2@abc.com",
                    DisplayName = "Test 2",
                },
                Team = new List<TeamMember>() {new TeamMember()
                {
                    Id = "abc@abc.com",
                    Email = "abc@abc.com",
                    DisplayName = "Test",
                    Roles = new List<string> {
                        WellKnownUserRoles.QA,
                        }
                    }
                }
            }
        };

        _repository.Setup(m => m.Query()).Returns(plugins.AsQueryable());


        var result = _pluginService.GetPlugins();

        Assert.NotNull(result);
        Assert.Single(result);
        Assert.Equal("2", result[0].Id);
    }

}
