namespace Slb.Prism.RO.Service.Fuse.WebApi.DTOs
{
    public class ApprovalCreate
    {
        public string ApprovalType { get; set; }

        /// <summary>
        /// <see cref="WellKnownApprovalActionType"/>
        /// </summary>
        public string Action { get; set; }

        public string Comment { get; set; }
    }
}
