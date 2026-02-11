using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Utils;

public static class BuildStateHelper
{
    public static void CreateBuild(Build build, User user)
    {
        build.BuildType = WellKnownBuildTypes.New;
        build.CreatedDate = DateTime.UtcNow;
        build.CreatedBy = user;
    }

    public static void MoveBuildToProduction(Build build, User user)
    {
        build.BuildType = WellKnownBuildTypes.Production;
        build.ReleaseStatus = WellKnownReleaseStatus.AvailableInStore;
        build.ModifiedDate = DateTime.UtcNow;
        build.ModifiedBy = user;
        build.SubmittedToStoreBy = build.ModifiedBy;
        build.SubmittedToStoreDate = build.ModifiedDate;
    }

    public static void MoveBuildToReview(Build build, User user)
    {
        build.ReleaseStatus = WellKnownReleaseStatus.PendingQaValidation;
        build.ModifiedBy = user;
        build.ModifiedDate = DateTime.UtcNow;
        build.SubmittedForReviewBy = build.ModifiedBy;
        build.SubmittedForReviewDate = build.ModifiedDate;
    }

    public static void ResetBuild(Build build, User user)
    {
        object approvals = null;
        if (build.Approvals?.Any() == true)
        {
            approvals = build.Approvals;
            build.Approvals = new List<Approval>(0);
        }

        build.ReleaseStatus = WellKnownReleaseStatus.New;
        build.ModifiedBy = user;
        build.ModifiedDate = DateTime.UtcNow;
        build.SubmittedForReviewBy = null;
        build.SubmittedForReviewDate = null;
        build.SubmittedToStoreBy = null;
        build.SubmittedToStoreDate = null;
    }
}