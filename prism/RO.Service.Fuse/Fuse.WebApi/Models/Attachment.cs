using Slb.Prism.RO.Service.Fuse.WebApi.DB;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Models
{
    public class Attachment : DbEntityBase
    {
        public string ParentId { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public string FileId { get; set; }
        public long Length { get; set; }

        public DateTime CreatedDate { get; set; }
        public User CreatedBy { get; set; }


        public DateTime? DeletedDate { get; set; } = null;
        public User? DeletedBy { get; set; } = null;
    }
}
