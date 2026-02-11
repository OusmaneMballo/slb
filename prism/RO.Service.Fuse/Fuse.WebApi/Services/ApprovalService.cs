using Slb.Prism.RO.Service.Fuse.WebApi.Models;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Services;

public class ApprovalConfiguration
{
    public string[] Types { get; set; }
    public string[] Actions { get; set; } = WellKnownApprovalActionType.Actions;
}

public interface IApprovalService
{
    Dictionary<string, string[]> Validate(Approval approval, ApprovalConfiguration config);
}

public class ApprovalService : IApprovalService
{
    public Dictionary<string, string[]> Validate(Approval approval, ApprovalConfiguration config)
    {
        var errors = new Dictionary<string, string[]>();
        if (approval == null)
        {
            //TODO. Should we return an error instead?
            return errors;
        }
        var type = config.Types.FirstOrDefault(t =>
            string.Equals(t, approval.ApprovalType, StringComparison.InvariantCultureIgnoreCase));
        if (type != null)
            approval.ApprovalType = type;
        else
            errors.Add(nameof(approval.ApprovalType), new[] { "Invalid value" });

        var action = config.Actions.FirstOrDefault(a =>
            string.Equals(a, approval.Action, StringComparison.InvariantCultureIgnoreCase));
        if (action != null)
            approval.Action = action;
        else
            errors.Add(nameof(approval.Action), new[] { "Invalid value" });

        if (approval.Action == WellKnownApprovalActionType.Rejected
            && string.IsNullOrWhiteSpace(approval.Comment))
            errors.Add(nameof(approval.Comment), new[] { $"{nameof(approval.Comment)} is required for specified action" });

        return errors;
    }
}
