using static Dormitory.Domain.Data.Enumirator;
namespace Dormitory.Domain.Audit
{
    public class AuditLog
    {
        public RecordStatus RecordStatus { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string UpdatedBy { get; set; } = string.Empty;
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public DateTime? UpdatedDate { get; set; } = DateTime.Now;
    }
}
