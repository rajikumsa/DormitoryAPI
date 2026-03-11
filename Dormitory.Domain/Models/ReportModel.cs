namespace Dormitory.Domain.Models
{
    public class ReportModel
    {
        public List<Student> Students { get; set; }
        public List<RoomAssignment> RoomAssignments { get; set; }
        public List<BlockRoom> BlockRooms { get; set; }
        public List<BlockAssignment> BlockAssignments { get; set; }
    }
}
