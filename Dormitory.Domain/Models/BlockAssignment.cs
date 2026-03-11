using Dormitory.Domain.Audit;
using static Dormitory.Domain.Data.Enumirator;
namespace Dormitory.Domain.Models;

public class BlockAssignment : AuditLog
    {
        public int Id { get; set; }
        public string BlockId { get; set; }
        public Gender Gender { get; set; }
        public string YearOfAssignment { get; set; }
        public Status Status { get; set; }
}

