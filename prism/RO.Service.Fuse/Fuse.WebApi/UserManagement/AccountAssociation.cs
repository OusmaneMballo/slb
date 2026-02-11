using System.Text.Json.Serialization;

namespace Slb.Prism.RO.Service.Fuse.WebApi.UserManagement
{
    public class GroupAssociation
    {
        [JsonPropertyName("groupId")]
        public string GroupId { get; set; }

        [JsonPropertyName("departmentId")]
        public string DepartmentId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class DepartmentAssociation
    {
        [JsonPropertyName("departmentId")]
        public string DepartmentId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class AccountAssociation
    {
        [JsonPropertyName("billingAccountId")]
        public string BillingAccountId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("departmentAssociations")]
        public DepartmentAssociation[] DepartmentAssociations { get; set; }

        [JsonPropertyName("groupAssociations")]
        public GroupAssociation[] GroupAssociations { get; set; }
    }
}
