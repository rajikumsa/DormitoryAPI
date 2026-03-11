using Dormitory.Domain.Models;
using DormitoryAPI.DTOs.Student;

namespace DormitoryAPI.Mappings
{
    public static class StudentMappers
    {
        public static StudentDTOs ToStudentDTOs(this Student studentModel)
        {
            return new StudentDTOs
            {
                StudentId = studentModel.StudentId,
                Name = studentModel.Name,
                Gender = studentModel.Gender,
                Seniority = studentModel.Seniority,
                Department = studentModel.Department
            };
        }
        public static Student ToStudent(this CreateStudentRequestDTOs dto)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            return new Student
            {
                StudentId = dto.StudentId,
                Name = dto.Name,
                Gender = dto.Gender,
                Seniority = dto.Seniority,
                Department = dto.Department,
            };
        }
    }
}
