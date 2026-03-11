using System.ComponentModel.DataAnnotations;
using static Dormitory.Domain.Data.Enumirator;

namespace DormitoryAPI.DTOs.BlockRoom
{
    public class BlockRoomDTOs
    {
        [Required(ErrorMessage = "BlockId is required.")]
        [StringLength(30, ErrorMessage = "BlockId cannot exceed 30 characters.")]
        public string BlockId { get; set; }

        [Required(ErrorMessage = "RoomNumber is required.")]
        [StringLength(20, ErrorMessage = "RoomNumber cannot exceed 20 characters.")]
        public string RoomNumber { get; set; }

        [Required(ErrorMessage = "Capacity is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than zero.")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public Status Status { get; set; }
    }
}
