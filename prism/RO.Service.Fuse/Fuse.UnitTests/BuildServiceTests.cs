using Moq;
using Xunit;

using Slb.Prism.RO.Service.Fuse.WebApi;
using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;
using Microsoft.Extensions.Logging;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class BuildServiceTests
{
    private Mock<IRepository<Build>> _buildRepository;
    private readonly Mock<IUserService> _userService;
    private readonly Mock<IAuditLogService> _auditLogService;
    private readonly ApprovalService _approvalService;
    private readonly Mock<IPluginService> _pluginService;
    private readonly Mock<IAppStoreService> _appStoreService;
    private readonly Mock<ILogger<IBuildService>> _logger;

    private readonly BuildService _buildService;

    public BuildServiceTests()
    {
        _buildRepository = new Mock<IRepository<Build>>();
        _pluginService = new Mock<IPluginService>();
        _userService = new Mock<IUserService>();
        _auditLogService = new Mock<IAuditLogService>();
        _approvalService = new ApprovalService();
        _appStoreService = new Mock<IAppStoreService>();
        _logger = new Mock<ILogger<IBuildService>>();

        _buildService = new BuildService(
           _buildRepository.Object,
           _pluginService.Object,
           _userService.Object,
           _approvalService,
           _appStoreService.Object,
           _auditLogService.Object,
           _logger.Object);
    }

    [Fact]
    public async Task GetBuildsByPluginId_ShouldThrowException_WhenPluginNotExist()
    {
        const string pluginId = "123";
        var plugins = new List<Plugin>
        {
            new Plugin { Id = "1", Name = "Plugin 1" },
        };

        _pluginService.Setup(m => m.GetPluginAsync(It.Is<string>(x => x == pluginId), It.IsAny<CancellationToken>())).ReturnsAsync(plugins.FirstOrDefault(x => x.Id == pluginId));

        await Assert.ThrowsAnyAsync<ProblemDetailsException>(() => _buildService.GetBuildsAsync(pluginId));
    }

    [Fact]
    public async Task GetBuildsByPluginId_ShouldGetBuilds()
    {
        const string pluginId = "1";
        var plugins = new List<Plugin>
        {
            new Plugin { Id = "1", Name = "Plugin 1" },
            new Plugin { Id = "2", Name = "Plugin 2", Status = WellKnownPluginRegistrationStatus.PendingBusinessReview }
        };

        _pluginService.Setup(m => m.PluginLookupAsync(It.Is<string>(x => x == pluginId), It.IsAny<CancellationToken>())).ReturnsAsync(plugins.FirstOrDefault(x => x.Id == pluginId));
        var builds = await _buildService.GetBuildsAsync(pluginId);

        Assert.NotNull(builds);
    }

    [Fact]
    public async Task CreateBuild_ShouldThrowException_WhenPluginNotExist()
    {
        var build1 = new Build { Id = "1", Name = "build 1", PluginId = "" };
        var build2 = new Build { Id = "1", Name = "build 2", PluginId = "1" };

        await Assert.ThrowsAnyAsync<ProblemDetailsException>(() => _buildService.CreateBuildAsync(build1));
        await Assert.ThrowsAnyAsync<ProblemDetailsException>(() => _buildService.CreateBuildAsync(build2));
    }

    [Fact]
    public async Task CreateBuild_ShouldCreateBuild()
    {
        var plugin = new Plugin { Id = "123", Name = "Plugin 1" };
        var build = new Build { Id = "1", Name = "build 1", PluginId = "123", Version  = "1.0.0"};

        _pluginService.Setup(m => m.GetPluginByExternalId("123")).Returns(plugin);
        _userService.Setup(m => m.GetCurrentUser()).Returns(new User() { DisplayName = "toto" });
        _buildRepository.Setup(b => b.Create(build, CancellationToken.None))
            .Returns(Task.FromResult(new Build { Id = "1", Name = "build 1", PluginId = "123", CreatedBy = new User() { DisplayName = "toto" } }));
        var result = await _buildService.CreateBuildAsync(build);

        Assert.NotNull(result);
        Assert.Equal("toto", result.CreatedBy.DisplayName);
        Assert.Equal("New", result.BuildType.ToString());
    }

    [Fact]
    public async Task ShouldThrowBuildIdIsMissingException()
    {
        var buildIds = new string[0];
        var isHidden = false;

        await Assert.ThrowsAnyAsync<ProblemDetailsException>(() => _buildService.HideBuildsToProduction(buildIds, isHidden));
    }

    [Fact]
    public void Get_Qa_Awainting_Builds()
    {
        var user = new User()
        {
            Id = "123",
            DisplayName = "toto",
            Email = "abc@abc.com",
        };
        _userService.Setup(m => m.GetCurrentUser()).Returns(user);
        var plugin = new Plugin { Id = "123", Name = "Plugin 1", PluginId = "Plugin 1", Team = new List<TeamMember>() {new TeamMember()
        {
            Id = "123",
            DisplayName = "toto",
            Email = "abc@abc.com",
            Roles = new List<string> {
                WellKnownUserRoles.QA,
            }
        } } };
        var build = new Build { Id = "1", Name = "build 1", PluginId = "Plugin 1", ReleaseStatus = WellKnownReleaseStatus.PendingQaValidation, BuildType = WellKnownBuildTypes.ReleaseCandidate, CreatedBy = user };

        _pluginService.Setup(m => m.GetPluginByExternalId("Plugin 1")).Returns(plugin);
        _buildRepository.Setup(b => b.Query())
            .Returns((new List<Build>() { build }).AsQueryable());
        var result = _buildService.GetAwaitingApprovalBuilds(WellKnownUserRoles.QA);

        Assert.NotNull(result);
        Assert.Single(result);
    }

    [Fact]
    public void Get_Architect_Awainting_Builds()
    {
        var user = new User()
        {
            Id = "123",
            DisplayName = "toto",
            Email = "abc@abc.com",
        };
        _userService.Setup(m => m.GetCurrentUser()).Returns(user);
        var plugin = new Plugin
        {
            Id = "123",
            Name = "Plugin 1",
            PluginId = "Plugin 1",
        };
        var build = new Build { Id = "1", Name = "build 1", PluginId = "Plugin 1", ReleaseStatus = WellKnownReleaseStatus.PendingArchitectValidation, BuildType = WellKnownBuildTypes.ReleaseCandidate, CreatedBy = user };

        _pluginService.Setup(m => m.GetPlugins()).Returns(new Plugin[] { plugin });
        _buildRepository.Setup(b => b.Query())
            .Returns((new List<Build>() { build }).AsQueryable());
        var result = _buildService.GetAwaitingApprovalBuilds(WellKnownUserRoles.Store);

        Assert.NotNull(result);
        Assert.Single(result);
    }
}
