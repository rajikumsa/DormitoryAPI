using Dormitory.Domain.Audit;
using static Dormitory.Domain.Data.Enumirator;
namespace Dormitory.Domain.Models;
public class BlockRoom : AuditLog
{
    public int Capacity { get; set; }
    public int Id { get; set; }
    public string BlockId { get; set; }
    public string RoomNumber { get; set; }
    public Status Status { get; set; }
    public int Remaining { get; set; }
    public int Assigned { get; set; }
}

