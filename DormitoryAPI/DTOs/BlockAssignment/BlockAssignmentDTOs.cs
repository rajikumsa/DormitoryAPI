using System.ComponentModel.DataAnnotations;
using static Dormitory.Domain.Data.Enumirator;

namespace DormitoryAPI.DTOs.BlockAssignment
{
    public class BlockAssignmentDTOs
    {
        [Required(ErrorMessage = "BlockId is required.")]
        [StringLength(100, ErrorMessage = "BlockId cannot be longer than 100 characters.")]
        public string BlockId { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "YearOfAssignment is required.")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "YearOfAssignment must be a 4-digit year.")]
        public string YearOfAssignment { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        public Status Status { get; set; }
    }
}
