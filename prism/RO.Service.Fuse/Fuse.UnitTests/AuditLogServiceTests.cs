using Microsoft.Extensions.Logging;

using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Services;

using Xunit;
using Moq;

using Slb.Prism.RO.Service.Fuse.UnitTests.Utilities;
using Slb.Prism.RO.Service.Fuse.WebApi;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class AuditLogServiceTests
{
    private readonly InMemoryDB<AuditLogEntry> _repository;
    private readonly Mock<IUserService> _userService;
    private readonly Mock<ILogger<IAuditLogService>> _logger;

    private readonly AuditLogService _auditLogService;

    public AuditLogServiceTests()
    {
        _repository = new InMemoryDB<AuditLogEntry>();
        _userService = new Mock<IUserService>();
        _logger = new Mock<ILogger<IAuditLogService>>();

        _auditLogService = new AuditLogService(
            _repository,
            _userService.Object,
            _logger.Object);
    }

    [Fact]
    public async Task Log_Without_Snapshot()
    {
        var result = await _auditLogService.Log("entity-id", "entity-type", "a test message");

        Assert.NotNull(result);
        Assert.Equal("entity-id", result.EntityId);
        Assert.Equal("entity-type", result.EntityType);
        Assert.Equal("a test message", result.Message);
        Assert.Null(result.Snapshot);
        Assert.Null(result.SnapshotType);
    }

    [Fact]
    public async Task Log_with_DBEntity()
    {
        var plugin = new Plugin { Type = "entity-type" };
        var entityID = plugin.Id;
        var entityType = plugin.Type;

        var result = await _auditLogService.Log(plugin, "a test message");

        Assert.NotNull(result);
        Assert.Equal(entityID, result.EntityId);
        Assert.Equal(entityType, result.EntityType);
        Assert.Equal("a test message", result.Message);
        Assert.Null(result.Snapshot);
        Assert.Null(result.SnapshotType);
    }

    [Fact]
    public void List_Bad_Parameter()
    {
        Assert.Throws<ProblemDetailsException>(() => _auditLogService.List(null));

        Assert.Throws<ProblemDetailsException>(() => _auditLogService.List(""));
    }
}
