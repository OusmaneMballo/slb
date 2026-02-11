using Xunit;

using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;
using Slb.Prism.RO.Service.Fuse.WebApi;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class StatusUpdaterTests
{
    [Fact]
    public void RefreshReleaseStatus_Without_Approvals()
    { 
        var build = CreateBuild();
        var user = CreateUser();

        var result= StatusUpdater.RefreshReleaseStatus(build, user);

        Assert.True(result);
        Assert.Equal(WellKnownReleaseStatus.PendingQaValidation, build.ReleaseStatus);
        Assert.Equal(user, build.ModifiedBy);
    }

    [Fact]
    public void RefreshPluginStatus_Without_Approvals()
    {
        var plugin = CreatePlugin();
        var user = CreateUser();

        var result = StatusUpdater.RefreshPluginStatus(plugin, user);

        Assert.True(result);
        Assert.Equal("PendingBusinessReview", plugin.Status);
        Assert.Equal(user, plugin.ModifiedBy);
    }

    [Fact]
    public void RefreshPluginStatus_With_BusinessOnly()
    {
        var plugin = CreatePlugin();
        var user = CreateUser();
        plugin.Approvals.Add(new Approval()
        {
            Action = WellKnownApprovalActionType.Accepted,
            ApprovalType = WellKnownPluginApprovalType.Business,
            User = user,
            Comment = "Test"

        });

        var result = StatusUpdater.RefreshPluginStatus(plugin, user);

        Assert.True(result);
        Assert.Equal("PendingTechnicalReview", plugin.Status);
        Assert.Equal(user, plugin.ModifiedBy);
    }

    [Fact]
    public void RefreshPluginStatus_With_TechnicalOnly()
    {
        var plugin = CreatePlugin();
        var user = CreateUser();
        plugin.Approvals.Add(new Approval()
        {
            Action = WellKnownApprovalActionType.Accepted,
            ApprovalType = WellKnownPluginApprovalType.Technical,
            User = user,
            Comment = "Test"

        });

        var result = StatusUpdater.RefreshPluginStatus(plugin, user);

        Assert.True(result);
        Assert.Equal("PendingBusinessReview", plugin.Status);
        Assert.Equal(user, plugin.ModifiedBy);
    }

    [Fact]
    public void RefreshPluginStatus_With_BusinessAndTechnical()
    {
        var plugin = CreatePlugin();
        var user = CreateUser();
        plugin.Approvals.Add(new Approval()
        {
            Action = WellKnownApprovalActionType.Accepted,
            ApprovalType = WellKnownPluginApprovalType.Business,
            User = user,
            Comment = "Test"

        });
        plugin.Approvals.Add(new Approval()
        {
            Action = WellKnownApprovalActionType.Accepted,
            ApprovalType = WellKnownPluginApprovalType.Technical,
            User = user,
            Comment = "Test"

        });

        var result = StatusUpdater.RefreshPluginStatus(plugin, user);

        Assert.True(result);
        Assert.Equal("Accepted", plugin.Status);
        Assert.Equal(user, plugin.ModifiedBy);
    }

    [Fact]
    public void RefreshPluginStatus_Revoke_Business_If_Pending_Techincal()
    {
        var plugin = CreatePlugin();
        plugin.Status = WellKnownPluginRegistrationStatus.PendingTechnicalReview;
        var user = CreateUser();

        var result = StatusUpdater.RefreshPluginStatus(plugin, user);

        Assert.True(result);
        Assert.Equal("PendingBusinessReview", plugin.Status);
        Assert.Equal(user, plugin.ModifiedBy);
    }

    private static User CreateUser()
    {
        return new User
        {
            Id = "123",
            DisplayName = "John Doe",
            Surname = "Doe",
            GivenName = "John",
            Email = "j.doe@world.com"
        };
    }

    private static Plugin CreatePlugin()
    {
        return new Plugin
        {
            Id = "123",
            Approvals = new List<Approval>()
        };
    }

    private static Build CreateBuild()
    {
        return new Build
        {
            PluginId = "slb-automation-automate",
            Name = "Automate",
            Version = "34.4.69",
            BuildId = "1234",
            Approvals = new List<Approval>()
        };
    }
}
