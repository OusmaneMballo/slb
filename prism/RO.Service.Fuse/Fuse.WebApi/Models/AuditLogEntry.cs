using Slb.Prism.RO.Service.Fuse.WebApi.DB;

namespace Slb.Prism.RO.Service.Fuse.WebApi.Models
{
    public class AuditLogEntry: DbEntityBase
    {
        public string EntityId { get; set; }
        public string EntityType { get; set; }

        public string Message { get; set; }
        public User User { get; set; }
        public DateTime Date { get; set;  }
        public string Snapshot { get; set; }
        public string SnapshotType { get; set; }
    }
}
