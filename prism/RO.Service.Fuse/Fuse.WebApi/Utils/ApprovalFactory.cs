using Slb.Prism.RO.Service.Fuse.WebApi.Services;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Utils;

public static class ApprovalFactory
{
    public static ApprovalConfiguration CreatePluginApprovalConfiguration()
    {
        return new ApprovalConfiguration() { Types = WellKnownPluginApprovalType.Types };
    }

    public static ApprovalConfiguration CreateBuildApprovalConfiguration()
    {
        return new ApprovalConfiguration() { Types = WellKnownBuildApprovalType.Types };
    }
}