using Dormitory.Domain.Models;

namespace Dormitory.Domain.Interfaces
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<Student> GetStudentByIdAsync(string studentId);
        Task AddStudentAsync(Student student);
        Task UpdateStudentAsync(Student student);
        Task DeleteStudentAsync(string studentId);
        Task<bool> StudentExistsAsync(string studentId);
    }
}
