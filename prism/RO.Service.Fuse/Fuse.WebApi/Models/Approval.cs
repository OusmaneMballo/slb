namespace Slb.Prism.RO.Service.Fuse.WebApi.Models;

public class Approval
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    public string ApprovalType { get; set; }

    public DateTime Date { get; set; }

    public User User { get; set; }

    /// <summary>
    /// <see cref="WellKnownApprovalActionType"/>
    /// </summary>
    public string Action { get; set; }

    public string Comment { get; set; }
}
