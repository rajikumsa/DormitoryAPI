using Microsoft.AspNetCore.Mvc;
using universityDormitoryAPI.Data;
using universityDormitoryAPI.Models;
using System.Collections.Generic;
using System.Linq;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly DormitoryContext _context;

    public StudentsController(DormitoryContext context)
    {
        _context = context;
    }

    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetStudents()
    {
        return _context.Students.ToList();
    }

    [HttpGet("{id}")]
    public ActionResult<Student> GetStudent(string id)
    {
        var student = _context.Students.Find(id);

        if (student == null)
        {
            return NotFound();
        }

        return student;
    }

    [HttpPost]
    public ActionResult<Student> PostStudent(Student student)
    {
        _context.Students.Add(student);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetStudent), new { id = student.StudentID }, student);
    }
}
