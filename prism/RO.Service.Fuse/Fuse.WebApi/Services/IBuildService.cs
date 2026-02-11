using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public interface IBuildService
{
    Build[] GetBuilds();
    Task<Build[]> GetArchivedBuildsAsync(string pluginId);
    Task<Build[]> GetBuildsAsync(string pluginId, string buildType = null);

    bool IsValidBuildType(string buildType);

    Task<Build> GetBuildAsync(string id, CancellationToken cancellationToken = default);
    Task DeleteBuildAsync(string id, CancellationToken cancellationToken = default);
    Task<Build> CreateBuildAsync(Build build, CancellationToken cancellationToken = default);
    Task<Build> UpdateBuildAsync(Build build, CancellationToken cancellationToken = default);
    public Task<Build> SubmitBuildForReviewAsync(string id, CancellationToken cancellationToken = default);
    public Task<Build> ResetBuildAsync(string id, CancellationToken cancellationToken = default);

    Task<Build> PromoteToProduction(string buildId, CancellationToken cancellationToken = default);
    Task<IList<Build>> ArchiveRestoreBuilds(string[] buildIds, bool isArchived, CancellationToken cancellationToken = default);
    Task<IList<Build>> ChangeBuildsType(string[] buildIds, string buildType, CancellationToken cancellationToken = default);

    Task<Approval> AddApprovalAsync(string buildId, Approval approval, CancellationToken cancellationToken = default);
    Task RevokeApprovalAsync(string buildId, string approvalId, CancellationToken cancellationToken = default);
    Task<Build[]> GetBuildsHiddenToProductionAsync(string pluginId, CancellationToken cancellationToken = default);
    Task<IList<Build>> HideBuildsToProduction(string[] buildIds, bool isHidden, CancellationToken cancellationToken = default);
    
    
    PendingBuild[] GetAwaitingApprovalBuilds(string role, CancellationToken cancellationToken = default);

}
