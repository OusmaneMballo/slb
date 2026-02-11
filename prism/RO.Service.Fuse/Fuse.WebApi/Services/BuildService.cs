using Slb.Prism.RO.Service.Fuse.WebApi.DB;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public class BuildService : IBuildService
{
    private readonly IReadOnlyDictionary<string, IReadOnlySet<string>> _statusMap = new Dictionary<string, IReadOnlySet<string>>(4, StringComparer.OrdinalIgnoreCase)
    {
        { WellKnownBuildTypes.New, new HashSet<string>(1, StringComparer.OrdinalIgnoreCase) { WellKnownBuildTypes.ReleaseCandidate } },
        { WellKnownBuildTypes.ReleaseCandidate, new HashSet<string>(2, StringComparer.OrdinalIgnoreCase) { WellKnownBuildTypes.New, WellKnownBuildTypes.Production } },
        { WellKnownBuildTypes.Production, new HashSet<string>(0, StringComparer.OrdinalIgnoreCase) },
    };

    private readonly IRepository<Build> _buildRepository;
    private readonly IPluginService _pluginService;
    private readonly IUserService _userService;
    private readonly IApprovalService _approvalService;
    private readonly IAuditLogService _auditLogService;
    private readonly IAppStoreService _appStoreService;
    private readonly ILogger<IBuildService> _logger;

    public BuildService(
        IRepository<Build> buildRepository,
        IPluginService pluginService,
        IUserService userService,
        IApprovalService approvalService,
        IAppStoreService appStoreService,
        IAuditLogService auditLogService,
        ILogger<IBuildService> logger)
    {
        _buildRepository = buildRepository ?? throw new ArgumentNullException(nameof(buildRepository));
        _pluginService = pluginService ?? throw new ArgumentNullException(nameof(pluginService));
        _userService = userService ?? throw new ArgumentNullException(nameof(userService));
        _approvalService = approvalService ?? throw new ArgumentNullException(nameof(approvalService));
        _appStoreService = appStoreService ?? throw new ArgumentNullException(nameof(appStoreService));
        _auditLogService = auditLogService ?? throw new ArgumentNullException(nameof(auditLogService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool IsValidBuildType(string status) => status != null && _statusMap.ContainsKey(status);

    public bool IsValidTransition(string oldStatus, string newStatus)
        => _statusMap.ContainsKey(oldStatus) && _statusMap[oldStatus].Contains(newStatus);


    public Build[] GetBuilds()
    {
        var builds = _buildRepository.Query().ToArray();
        return builds;
    }

    /// <summary>
    /// Returns archived builds by plugin
    /// </summary>
    /// <param name="pluginId">Assigned plugin id</param>
    /// <returns></returns>
    public async Task<Build[]> GetArchivedBuildsAsync(string pluginId)
    {
        var plugin = await _pluginService.PluginLookupAsync(pluginId);
        if (plugin == null)
            throw new ProblemDetailsException($"Can not find plugin with Id='{pluginId}'");

        var query = _buildRepository.Query();
        query = query.Where(b => b.PluginId == plugin.PluginId && b.IsArchived);

        return query.ToArray();
    }

    /// <summary>
    /// Returns builds by plugin and type
    /// </summary>
    /// <param name="pluginId">Assigned plugin id</param>
    /// <param name="buildType">New,ReleaseCandidate,Production</param>
    /// <returns></returns>
    public async Task<Build[]> GetBuildsAsync(string pluginId, string buildType = null)
    {
        var plugin = await _pluginService.PluginLookupAsync(pluginId);
        if (plugin == null)
        {
            throw new ProblemDetailsException($"Can not find plugin with Id='{pluginId}'");
        }

        var query = _buildRepository.Query();
        query = string.IsNullOrEmpty(buildType)
            ? query.Where(b => b.PluginId == plugin.PluginId)
            : query.Where(b => b.PluginId == plugin.PluginId && b.BuildType == buildType && b.IsArchived == false);

        return query.ToArray();
    }

    public Task<Build> GetBuildAsync(string id, CancellationToken cancellationToken = default)
    {
        return _buildRepository.Get(id, cancellationToken);
    }

    public async Task DeleteBuildAsync(string id, CancellationToken cancellationToken = default)
    {
        var build = await _buildRepository.Get(id, cancellationToken);
        if (build == null)
            return;

        await _buildRepository.Delete(id, cancellationToken);
        await _auditLogService.Log(build, $"Build '{build.BuildId}' has been deleted.");
    }

    public async Task<Build> CreateBuildAsync(Build build, CancellationToken cancellationToken = default)
    {
        if (build == null)
            throw new ProblemDetailsException($"{nameof(build)} can not be null");

        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(build?.PluginId))
            errors.Add(nameof(Build.PluginId), new string[] { $"{nameof(Build.PluginId)} is missing" });
        if (string.IsNullOrWhiteSpace(build?.Version))
            errors.Add(nameof(Build.Version), new string[] { $"{nameof(Build.Version)} is missing" });
        if (errors.Count > 0)
            throw new ValidationProblemDetailsException("Build is invalid", errors);

        // only create builds for plugins that exist and in accepted status
        var plugin = _pluginService.GetPluginByExternalId(build.PluginId) ?? throw new ProblemDetailsException($"plugin with id='{build.PluginId}' doesn't exist");

        if (_buildRepository.Query().Any(f => f.PluginId == plugin.PluginId && f.Version == build.Version))
            throw new ProblemDetailsException($"There is already another build with the same Version = {build.Version}");

        BuildStateHelper.CreateBuild(build, _userService.GetCurrentUser());
        var result = await _buildRepository.Create(build, cancellationToken);
        await _auditLogService.Log(result, "Build has been created");
        return result;
    }

    public async Task<Build> UpdateBuildAsync(Build build, CancellationToken cancellationToken = default)
    {
        build.ModifiedDate = DateTime.UtcNow;
        build.ModifiedBy = _userService.GetCurrentUser();
        var result = await _buildRepository.Update(build, cancellationToken);
        await _auditLogService.Log(result, "Build has been updated.");
        return result;
    }

    public async Task<Build> SubmitBuildForReviewAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ProblemDetailsException($"{nameof(id)} can't be null or empty");
        }

        var build = await _buildRepository.Get(id, cancellationToken) ?? throw new ProblemDetailsException($"Build with id={id} was not found");

        if (build.BuildType != WellKnownBuildTypes.ReleaseCandidate)
        {
            throw new ProblemDetailsException($"Build is not a release candidate");
        }

        if (build.ReleaseStatus != null && build.ReleaseStatus != WellKnownReleaseStatus.New)
        {
            throw new ProblemDetailsException($"Build can not be submitted for review from '{build.ReleaseStatus}' status");
        }

        BuildStateHelper.MoveBuildToReview(build, _userService.GetCurrentUser());

        var result = await _buildRepository.Update(build, cancellationToken);
        await _auditLogService.Log(result, "Build has been submitted for review.");
        return result;
    }

    public async Task<Build> ResetBuildAsync(string id, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ProblemDetailsException($"{nameof(id)} can't be null or empty");
        }

        var build = await _buildRepository.Get(id, cancellationToken) ?? throw new ProblemDetailsException($"Build with id={id} was not found");

        if (build.BuildType != WellKnownBuildTypes.ReleaseCandidate)
        {
            throw new ProblemDetailsException($"Build is not a release candidate");
        }

        if (build.ReleaseStatus == WellKnownReleaseStatus.AvailableInStore)
        {
            throw new ProblemDetailsException($"Build in {WellKnownReleaseStatus.AvailableInStore} status can not be reset");
        }

        BuildStateHelper.ResetBuild(build, _userService.GetCurrentUser());

        var result = await _buildRepository.Update(build, cancellationToken);

        var logMessage = $"Build status has been changed form '{build.ReleaseStatus}' to '{WellKnownReleaseStatus.New}'.";
        await _auditLogService.Log(build, logMessage);
        return result;
    }

    public async Task<Build> PromoteToProduction(string buildId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(buildId))
        {
            throw new ProblemDetailsException($"{nameof(buildId)} can't be null or empty");
        }

        var build = await _buildRepository.Get(buildId, cancellationToken);
        if (build == null)
        {
            throw new ProblemDetailsException($"Build with that Id='{buildId}' doesn't exist");
        }

        if (build.ReleaseStatus != WellKnownReleaseStatus.PendingRelease)
        {
            throw new ProblemDetailsException($"Build must be approved.");
        }

        const string newType = WellKnownBuildTypes.Production;
        if (!IsValidTransition(build.BuildType, newType))
        {
            throw new ProblemDetailsException($"Cannot change status from '{build.BuildType}' to '{newType}'");
        }

        //todo: check approval
        //todo: handel error code ?
        await _appStoreService.PublishToStore(build, cancellationToken);

        BuildStateHelper.MoveBuildToProduction(build, _userService.GetCurrentUser());

        var result = await _buildRepository.Update(build, cancellationToken);
        await _auditLogService.Log(result, "Build has been promoted to production.");
        return result;
    }

    public async Task<IList<Build>> ArchiveRestoreBuilds(string[] buildIds, bool isArchived, CancellationToken cancellationToken = default)
    {
        if (buildIds == null || buildIds.Length == 0)
        {
            throw new ProblemDetailsException("Build ids are missing.");
        }

        var updatedBuilds = new List<Build>();
        foreach (var build in _buildRepository.Query().Where(b => buildIds.Contains(b.Id)))
        {
            var logMessage = $"Build {build.BuildId} has been " + (isArchived ? "archived" : "restored");
            build.ModifiedDate = DateTime.UtcNow;
            build.ModifiedBy = _userService.GetCurrentUser();
            build.IsArchived = isArchived;

            var result = await _buildRepository.Update(build, cancellationToken);
            await _auditLogService.Log(result, logMessage);
            updatedBuilds.Add(result);
        }

        return updatedBuilds;
    }
    public async Task<IList<Build>> ChangeBuildsType(string[] buildIds, string buildType, CancellationToken cancellationToken = default)
    {
        if (!IsValidBuildType(buildType))
        {
            throw new ProblemDetailsException("Invalid build type.");
        }

        if (buildIds == null || buildIds.Length == 0)
        {
            throw new ProblemDetailsException("Build ids are missing.");
        }

        var updatedBuilds = new List<Build>();
        foreach (var build in _buildRepository.Query().Where(b => buildIds.Contains(b.Id)))
        {
            if (IsValidTransition(build.BuildType, buildType))
            {
                var logMessage = $"Build type has been changed from '{build.BuildType}' to '{buildType}'";
                build.BuildType = buildType;
                build.ReleaseStatus = buildType == WellKnownBuildTypes.ReleaseCandidate
                    ? WellKnownReleaseStatus.New
                    : build.ReleaseStatus;
                build.ModifiedDate = DateTime.UtcNow;
                build.ModifiedBy = _userService.GetCurrentUser();
                if (buildType == WellKnownBuildTypes.ReleaseCandidate)
                {
                    build.PromotedToReleaseBy = build.ModifiedBy;
                    build.PromotedToReleaseDate = build.ModifiedDate;
                }

                var result = await _buildRepository.Update(build, cancellationToken);
                await _auditLogService.Log(result, logMessage);
                updatedBuilds.Add(result);
            }
        }

        return updatedBuilds;
    }

    public async Task<Approval> AddApprovalAsync(string buildId, Approval approval, CancellationToken cancellationToken = default)
    {
        if (approval == null)
        {
            throw new ProblemDetailsException("Approval is missing");
        }

        var errors = _approvalService.Validate(approval, ApprovalFactory.CreateBuildApprovalConfiguration());
        if (errors.Count > 0)
        {
            throw new ValidationProblemDetailsException("Approval is invalid", errors);
        }

        var build = await GetBuildForReview(buildId, cancellationToken);

        var old = build.Approvals.FirstOrDefault(a => a.ApprovalType == approval.ApprovalType);
        if (old != null)
        {
            throw new ProblemDetailsException($"Approval with the same type already provided, please revoke it first");
        }

        approval.User = _userService.GetCurrentUser();
        approval.Date = DateTime.UtcNow;
        build.Approvals.Add(approval);
        var statusChanged = RefreshReleaseStatus(build);

        await _auditLogService.Log(build,
            $"{approval.ApprovalType} approval ('{approval.Action}') has been provided." + (statusChanged ? $"\nBuild status changed to '{build.ReleaseStatus}'." : string.Empty), approval);
        await _buildRepository.Update(build, cancellationToken);
        return approval;
    }

    public async Task RevokeApprovalAsync(string buildId, string approvalId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(buildId))
        {
            throw new ProblemDetailsException($"{nameof(buildId)} can't be null or empty");
        }
        if (string.IsNullOrWhiteSpace(approvalId))
        {
            throw new ProblemDetailsException($"{nameof(approvalId)} can't be null or empty");
        }

        var build = await GetBuildForReview(buildId, cancellationToken);
        var approval = build.Approvals?.FirstOrDefault(a => a.Id == approvalId) ?? throw new ProblemDetailsException($"Approval with id={approvalId} was not found");

        build.Approvals.Remove(approval);
        var statusChanged = RefreshReleaseStatus(build);

        await _auditLogService.Log(build, $"{approval.ApprovalType} approval has been revoked." + (statusChanged ? $"\nBuild status changed to '{build.ReleaseStatus}'" : string.Empty), approval);
        await _buildRepository.Update(build, cancellationToken);
    }

    private async Task<Build> GetBuildForReview(string buildId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(buildId))
        {
            throw new ProblemDetailsException($"{nameof(buildId)} can't be null or empty");
        }

        var build = await _buildRepository.Get(buildId, cancellationToken) ?? throw new ProblemDetailsException($"Plugin with id={buildId} was not found");
        if (build.BuildType != WellKnownBuildTypes.ReleaseCandidate)
        {
            throw new ProblemDetailsException($"Build is not in '{WellKnownBuildTypes.ReleaseCandidate}' state.");
        }

        if (build.ReleaseStatus == WellKnownReleaseStatus.New)
        {
            throw new ProblemDetailsException($"Build is not ready review.");
        }

        if (build.ReleaseStatus == WellKnownReleaseStatus.AvailableInStore)
        {
            throw new ProblemDetailsException($"Build is already available in store.");
        }

        build.Approvals ??= new List<Approval>();
        return build;
    }

    private bool RefreshReleaseStatus(Build build)
    {
        return StatusUpdater.RefreshReleaseStatus(build, _userService.GetCurrentUser());
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="pluginId"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="NotImplementedException"></exception>
    public async Task<Build[]> GetBuildsHiddenToProductionAsync(string pluginId, CancellationToken cancellationToken = default)
    {
        var plugin = await _pluginService.PluginLookupAsync(pluginId, cancellationToken);
        if (plugin == null)
        {
            throw new ProblemDetailsException($"Can not find plugin with Id='{pluginId}'");
        }

        var query = _buildRepository.Query().Where(b => b.PluginId == plugin.PluginId && b.IsHidden);

        return query.ToArray();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="buildIds"></param>
    /// <param name="isHidden"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="ProblemDetailsException"></exception>
    public async Task<IList<Build>> HideBuildsToProduction(string[] buildIds, bool isHidden, CancellationToken cancellationToken = default)
    {
        if (buildIds == null || buildIds.Length == 0)
        {
            throw new ProblemDetailsException("buildIds is empty.");
        }

        var currentUser = _userService.GetCurrentUser();
        var updatedBuilds = new List<Build>();

        foreach (var build in _buildRepository.Query().Where(b => buildIds.Contains(b.Id)))
        {
            var plugin = await _pluginService.PluginLookupAsync(build.PluginId, cancellationToken);
            if (plugin != null)
            {
                build.ModifiedDate = DateTime.UtcNow;
                build.ModifiedBy = currentUser;
                build.IsHidden = isHidden;

                var result = await _buildRepository.Update(build, cancellationToken);

                updatedBuilds.Add(build);

                var logMessage = $"Build {build.BuildId} has been " + (isHidden ? "hidden" : "restored");
                await _auditLogService.Log(result, logMessage);
            }
            else
            {
                _logger.LogError($"Show/Hide Plugin Error: no plugin found for build `{build.BuildId}`.");
            }
        }
        return updatedBuilds;
    }

    public PendingBuild[] GetAwaitingApprovalBuilds(string role, CancellationToken cancellationToken = default)
    {
        if (role.Equals(WellKnownUserRoles.QA))
            return GetQaValidationBuilds();
        else if (role.Equals(WellKnownUserRoles.Store))
            return GetArchitectApproverBuilds();

        return Array.Empty<PendingBuild>();
    }

    private PendingBuild[] GetQaValidationBuilds()
    {
        var builds = _buildRepository.Query().Where(b => b.ReleaseStatus == WellKnownReleaseStatus.PendingQaValidation && b.BuildType == WellKnownBuildTypes.ReleaseCandidate) ?? Enumerable.Empty<Build>();
        if (!builds.Any())
            return Array.Empty<PendingBuild>();

        // Get the current user's email
        var currentUserEmail = _userService.GetCurrentUser().Email;

        // Get plugins where the current user is in the QA team
        var plugins = builds.Select(b => b.PluginId).Distinct().Select(p => _pluginService.GetPluginByExternalId(p)).Where(p => p != null && p.Team != null && p.Team.Any(t => t.Roles != null && t.Roles.Contains(WellKnownUserRoles.QA) && t.Email == currentUserEmail)).ToArray();

        PendingBuild[] pendingBuilds = plugins.Select(p => new PendingBuild
        {
            PluginId = p.Id,
            PluginName = p.PluginId,
            Builds = builds.Where(b => b.PluginId == p.PluginId).Select(b => new AttentionRequiredBuilds
            {
                BuildId = b.Id,
                BuildName = b.Name,
                BuildVersion = b.Version
            }).ToArray()
        })
        .Where(pb => pb.Builds.Any())
        .ToArray();

        return pendingBuilds;
    }

    private PendingBuild[] GetArchitectApproverBuilds()
    {
        var builds = _buildRepository.Query().Where(b => b.ReleaseStatus == WellKnownReleaseStatus.PendingArchitectValidation && b.BuildType == WellKnownBuildTypes.ReleaseCandidate) ?? Enumerable.Empty<Build>();
        if (!builds.Any())
            return Array.Empty<PendingBuild>();

        // Get plugins where the current user is in the QA team
        var plugins = _pluginService.GetPlugins() ?? Enumerable.Empty<Plugin>();


        PendingBuild[] pendingBuilds = plugins.Select(p => new PendingBuild
        {
            PluginId = p.Id,
            PluginName = p.PluginId,
            Builds = builds.Where(b => b.PluginId == p.PluginId).Select(b => new AttentionRequiredBuilds
            {
                BuildId = b.Id,
                BuildName = b.Name,
                BuildVersion = b.Version
            }).ToArray()
        })
        .Where(pb => pb.Builds.Any())
        .ToArray();

        return pendingBuilds;
    }
}
