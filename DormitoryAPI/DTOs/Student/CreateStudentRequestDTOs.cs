using System.ComponentModel.DataAnnotations;
using static Dormitory.Domain.Data.Enumirator;

namespace DormitoryAPI.DTOs.Student
{
    public class CreateStudentRequestDTOs
    {
        [Required]
        [StringLength(10, MinimumLength = 5, ErrorMessage = "StudentId must be between 5 and 10 characters.")]
        public string StudentId { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        public Seniority Seniority { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Department cannot exceed 50 characters.")]
        public string Department { get; set; }
        public string RecordStatus { get; set; }
    }
}
