using Dormitory.Domain.Models;
using Dormitory.Domain.Interfaces;
using Dormitory.Domain.Data;
using Microsoft.EntityFrameworkCore;

namespace DormitoryAPI.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DormitoryContext _context;

        public StudentRepository(DormitoryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student> GetStudentByIdAsync(string studentId)
        {
            return await _context.Students.FindAsync(studentId);
        }

        public async Task AddStudentAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateStudentAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteStudentAsync(string studentId)
        {
            var student = await _context.Students.FindAsync(studentId);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> StudentExistsAsync(string studentId)
        {
            return await _context.Students.AnyAsync(e => e.StudentId == studentId);
        }
    }
}
