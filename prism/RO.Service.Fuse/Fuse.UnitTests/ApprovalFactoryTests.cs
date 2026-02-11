using Xunit;
using Slb.Prism.RO.Service.Fuse.WebApi.Utils;
using Slb.Prism.RO.Service.Fuse.WebApi;

namespace Slb.Prism.RO.Service.Fuse.UnitTests;

public class ApprovalFactoryTests
{
    [Fact]
    public void PluginApprovalConfiguration()
    {
        var config = ApprovalFactory.CreatePluginApprovalConfiguration();
        Assert.NotNull(config);

        Assert.Equal(2, config.Actions.Length);
        Assert.Contains(WellKnownApprovalActionType.Accepted, config.Actions);
        Assert.Contains(WellKnownApprovalActionType.Rejected, config.Actions);

        Assert.Equal(2, config.Types.Length);
        Assert.Contains(WellKnownPluginApprovalType.Business, config.Types);
        Assert.Contains(WellKnownPluginApprovalType.Technical, config.Types);
    }

    [Fact]
    public void BuildApprovalConfiguration()
    {
        var config = ApprovalFactory.CreateBuildApprovalConfiguration();
        Assert.NotNull(config);

        Assert.Equal(2, config.Actions.Length);
        Assert.Contains(WellKnownApprovalActionType.Accepted, config.Actions);
        Assert.Contains(WellKnownApprovalActionType.Rejected, config.Actions);

        Assert.Equal(2, config.Types.Length);
        Assert.Contains(WellKnownBuildApprovalType.Architect, config.Types);
        Assert.Contains(WellKnownBuildApprovalType.QualityAssurance, config.Types);
    }
}