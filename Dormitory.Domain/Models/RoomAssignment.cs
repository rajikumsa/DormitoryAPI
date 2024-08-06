using System.ComponentModel.DataAnnotations;

namespace universityDormitoryAPI.Models
{
    public class RoomAssignment
    {
        [Key] public string? StudentID { get; set; }
        public int RoomNumber { get; set; } 
        public string? Block { get; set; }
        public string? Ground { get; set; }
        public string? Year { get; set; }
        
    }
}
