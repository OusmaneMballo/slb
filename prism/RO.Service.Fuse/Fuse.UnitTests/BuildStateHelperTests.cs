using Xunit;

using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;
using Slb.Prism.RO.Service.Fuse.WebApi;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class BuildStateHelperTests
{
    [Fact]
    void CreateBuild()
    {
        var build = CreateDefaultBuild();
        var user = CreateDefaultUser();

        BuildStateHelper.CreateBuild(build, user);

        Assert.Equal(WellKnownBuildTypes.New, build.BuildType);
        Assert.Equal(user, build.CreatedBy);
    }

    [Fact]
    void MoveBuildToProduction()
    {
        var build = CreateDefaultBuild();
        var user = CreateDefaultUser();

        BuildStateHelper.MoveBuildToProduction(build, user);

        Assert.Equal(WellKnownBuildTypes.Production, build.BuildType);
        Assert.Equal(WellKnownReleaseStatus.AvailableInStore, build.ReleaseStatus);
        Assert.Equal(user, build.ModifiedBy);
        Assert.Equal(build.SubmittedToStoreBy, build.ModifiedBy);
        Assert.Equal(build.SubmittedToStoreDate, build.ModifiedDate);
    }

    [Fact]
    void MoveBuildToReview()
    {
        var build = CreateDefaultBuild();
        var user = CreateDefaultUser();

        BuildStateHelper.MoveBuildToReview(build, user);

        Assert.Equal(WellKnownReleaseStatus.PendingQaValidation, build.ReleaseStatus);
        Assert.Equal(user, build.ModifiedBy);
        Assert.Equal(build.SubmittedForReviewBy, build.ModifiedBy);
        Assert.Equal(build.SubmittedForReviewDate, build.ModifiedDate);
    }

    [Fact]
    void ResetBuild()
    {
        var build = CreateDefaultBuild();
        var user = CreateDefaultUser();

        BuildStateHelper.ResetBuild(build, user);

        Assert.Equal(WellKnownReleaseStatus.New, build.ReleaseStatus);
        Assert.Equal(user, build.ModifiedBy);
        Assert.Null(build.SubmittedForReviewBy);
        Assert.Null(build.SubmittedForReviewDate);
        Assert.Null(build.SubmittedToStoreBy);
        Assert.Null(build.SubmittedToStoreDate);
        Assert.Empty(build.Approvals);
    }

    [Fact]
    void BuildHiddenIsFalse()
    {
        var build = CreateDefaultBuild();

        Assert.False(build.IsHidden);
    }

    private User CreateDefaultUser()
    {
        return new User()
        {
            Id = "1",
            DisplayName = "John Doe"
        };
    }

    private Build CreateDefaultBuild()
    {
        return new Build()
        {
            Id = "1234",
            Approvals = new List<Approval>
            {
                new Approval
                {
                    ApprovalType = WellKnownBuildApprovalType.QualityAssurance,
                    Action = WellKnownApprovalActionType.Accepted
                },
                new Approval
                {
                    Id = "2",
                    ApprovalType = WellKnownBuildApprovalType.Architect,
                    Action = WellKnownApprovalActionType.Accepted
                }
            }
        };
    }
}
