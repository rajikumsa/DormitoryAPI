using System.ComponentModel.DataAnnotations;

namespace universityDormitoryAPI.Models
{
    public class Room
    {
        [Key] public int RoomNumber { get; set; }
        public string Block { get; set; }
        public string Ground { get; set; }
       
    }
}
