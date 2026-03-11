namespace Dormitory.Domain.Models;
    using Dormitory.Domain.Audit;
    public class RoomAssignment 
    {
        public int Id { get; set; }
        public string StudentId { get; set; }
        public string BlockId { get; set; }
        public int BlockRoomId { get; set; }
        public string Name { get; set; } 
        public DateTime AssignmentDate { get; set; }
        public virtual Student Student { get; set; }
        public virtual BlockRoom BlockRoom { get; set; }

  
}

