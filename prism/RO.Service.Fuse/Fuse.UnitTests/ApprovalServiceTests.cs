using Xunit;

using Slb.Prism.RO.Service.Fuse.WebApi.Services;
using Slb.Prism.RO.Service.Fuse.WebApi.Models;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;
using Slb.Prism.RO.Service.Fuse.WebApi;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class ApprovalServiceTests
{
    private readonly ApprovalService _approval;

    public ApprovalServiceTests()
    {
        _approval = new ApprovalService();
    }

    [Fact]
    public void NullParameters()
    {
        var result = _approval.Validate(null, null);
        Assert.Empty(result);
    }

    [Fact]
    public void EmptyApproval()
    {
        var approval = new Approval();
        var configuration = ApprovalFactory.CreateBuildApprovalConfiguration();
        var result = _approval.Validate(approval, configuration);
        Assert.NotEmpty(result);
    }

    [Fact]
    public void ApprovalAccepted()
    {
        var approval = new Approval()
        {
            ApprovalType = WellKnownPluginApprovalType.Business,
            Action = WellKnownApprovalActionType.Accepted,
            Comment = "good job"
        };
        var configuration = ApprovalFactory.CreatePluginApprovalConfiguration();

        var result = _approval.Validate(approval, configuration);
        Assert.Empty(result);
    }

    [Fact]
    public void ApprovalRejected()
    {
        var approval = new Approval()
        {
            ApprovalType = WellKnownPluginApprovalType.Technical,
            Action = WellKnownApprovalActionType.Rejected,
            Comment = "bad design"
        };
        var configuration = ApprovalFactory.CreatePluginApprovalConfiguration();

        var result = _approval.Validate(approval, configuration);
        Assert.Empty(result);
    }

    [Fact]
    public void BadApproval()
    {
        var approval = new Approval()
        {
            ApprovalType = "unknown function",
            Action = WellKnownApprovalActionType.Rejected,
            Comment = "bad design"
        };
        var configuration = ApprovalFactory.CreatePluginApprovalConfiguration();

        var result = _approval.Validate(approval, configuration);
        Assert.NotEmpty(result);
    }
}
