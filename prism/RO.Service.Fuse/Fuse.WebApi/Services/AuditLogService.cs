using System.Text.Json;

using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public interface IAuditLogService
{
    Task<AuditLogEntry> Log(string entityId, string entityType, string message, object snapshot = null);
    Task<AuditLogEntry> Log(DbEntityBase entity, string message, object snapshot = null);

    AuditLogEntry[] List(string entityId);
}

public class AuditLogService : IAuditLogService
{
    private readonly IUserService _userService;
    private readonly IRepository<AuditLogEntry> _repository;
    private readonly ILogger<IAuditLogService> _logger;

    public AuditLogService(
        IRepository<AuditLogEntry> repository,
        IUserService userService,
        ILogger<IAuditLogService> logger)
    {
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public Task<AuditLogEntry> Log(string parentId, string entityType, string message, object snapshot = null)
    {
        var json = snapshot != null ? JsonSerializer.Serialize(snapshot) : null;
        var type = snapshot?.GetType().FullName;

        var auditLog = new AuditLogEntry()
        {
            EntityId = parentId,
            EntityType = entityType,
            Message = message,
            Snapshot = json,
            SnapshotType = type,
            User = _userService.GetCurrentUser(),
            Date = DateTime.UtcNow
        };

        _logger.LogInformation("Fuse Log: {auditLog}", auditLog);
        return _repository.Create(auditLog);
    }

    public Task<AuditLogEntry> Log(DbEntityBase entity, string message, object snapshot = null)
        => Log(entity.Id, entity.Type, message, snapshot);

    public AuditLogEntry[] List(string entityId)
    {
        if (string.IsNullOrWhiteSpace(entityId))
        {
            _logger.LogError($"{nameof(entityId)} can't be null or empty");
            throw new ProblemDetailsException($"{nameof(entityId)} can't be null or empty");
        }

        return _repository.Query().Where(l => l.EntityId == entityId).ToArray();
    }
}