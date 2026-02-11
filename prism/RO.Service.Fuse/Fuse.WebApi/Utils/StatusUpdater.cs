using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Utils;

public static class StatusUpdater
{
    /// <summary>
    /// refresh the ReleaseStatus of a build based on its internal approvals
    /// </summary>
    /// <param name="build"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public static bool RefreshReleaseStatus(Build build, User user)
    {
        string status = WellKnownReleaseStatus.PendingQaValidation;
        var qa = build.Approvals.FindAll(a => a.ApprovalType == WellKnownBuildApprovalType.QualityAssurance);
        if (qa.Count > 0)
        {
            status = qa.Any(a => a.Action == WellKnownApprovalActionType.Rejected)
                ? WellKnownReleaseStatus.QaValidationFailed
                : WellKnownReleaseStatus.PendingArchitectValidation;
            if (status == WellKnownReleaseStatus.PendingArchitectValidation)
            {
                var arc = build.Approvals.FindAll(a => a.ApprovalType == WellKnownBuildApprovalType.Architect);
                if (arc.Count > 0)
                    status = arc.Any(a => a.Action == WellKnownApprovalActionType.Rejected)
                        ? WellKnownReleaseStatus.ArchitectValidationFailed
                        : WellKnownReleaseStatus.PendingRelease;
            }
        }

        var statusChanged = status != build.ReleaseStatus;
        if (statusChanged)
        {
            build.ReleaseStatus = status;
            build.ModifiedBy = user;
            build.ModifiedDate = DateTime.UtcNow;
        }

        return statusChanged;
    }

    /// <summary>
    /// refresh the Status of a Plugin based on its internal approvals
    /// </summary>
    /// <param name="plugin"></param>
    /// <param name="user"></param>
    /// <returns></returns>
    public static bool RefreshPluginStatus(Plugin plugin, User user)
    {
        if (plugin.Approvals.Any(a => a.Action == WellKnownApprovalActionType.Rejected))
        {
            return UpdatePluginStatus(plugin, WellKnownPluginRegistrationStatus.Rejected, user);
        }

        bool hasBusinessApprovals = plugin.Approvals.Any(x => x.ApprovalType == WellKnownPluginApprovalType.Business);
        bool allBusinessApprovalsAccepted = hasBusinessApprovals && plugin.Approvals
            .Where(x => x.ApprovalType == WellKnownPluginApprovalType.Business)
            .All(x => x.Action == WellKnownApprovalActionType.Accepted);

        bool hasTechnicalApprovals = plugin.Approvals.Any(x => x.ApprovalType == WellKnownPluginApprovalType.Technical);
        bool allTechnicalApprovalsAccepted = hasTechnicalApprovals && plugin.Approvals
            .Where(x => x.ApprovalType == WellKnownPluginApprovalType.Technical)
            .All(x => x.Action == WellKnownApprovalActionType.Accepted);

        var newStatus = plugin.Status;

        if (hasBusinessApprovals && allBusinessApprovalsAccepted && hasTechnicalApprovals && allTechnicalApprovalsAccepted)
        {
            newStatus = WellKnownPluginRegistrationStatus.Accepted;
        }
        else if (!hasBusinessApprovals || !allBusinessApprovalsAccepted)
        {
            newStatus = WellKnownPluginRegistrationStatus.PendingBusinessReview;
        }
        else if (!hasTechnicalApprovals || !allTechnicalApprovalsAccepted)
        {
            newStatus = WellKnownPluginRegistrationStatus.PendingTechnicalReview;
        }

        return UpdatePluginStatus(plugin, newStatus, user);
    }

    // Helper method to update the plugin status and modification details
    private static bool UpdatePluginStatus(Plugin plugin, string newStatus, User user)
    {
        if (plugin.Status != newStatus)
        {
            plugin.Status = newStatus;
            plugin.ModifiedBy = user;
            plugin.ModifiedDate = DateTime.UtcNow;
            return true;
        }

        return false;
    }
}