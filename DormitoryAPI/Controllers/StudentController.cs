using Dormitory.Domain.Models;
using Dormitory.Domain.Interfaces;
using DormitoryAPI.DTOs.Student;
using DormitoryAPI.Mappings;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging; // Added for logging

namespace DormitoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ILogger<StudentController> _logger; // Added for logging

        public StudentController(IStudentRepository studentRepository, ILogger<StudentController> logger)
        {
            _studentRepository = studentRepository;
            _logger = logger;
        }


      
        [HttpPost]
        public async Task<ActionResult<Student>> PostStudent(CreateStudentRequestDTOs createStudentDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateStudentRequestDTOs.");
                return BadRequest(ModelState);
            }

            if (createStudentDto == null)
            {
                _logger.LogWarning("CreateStudentRequestDTOs is null.");
                return BadRequest("Student data is required.");
            }

            try
            {
                var student = createStudentDto.ToStudent();
                await _studentRepository.AddStudentAsync(student);
                _logger.LogInformation("Student created successfully with ID: {StudentId}", student.StudentId);
                return CreatedAtAction(nameof(GetStudent), new { studentId = student.StudentId }, student);
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 2627)
            {
                _logger.LogWarning("Duplicate student ID detected: {StudentId}", createStudentDto.StudentId);
                return Conflict("A student with the same ID already exists.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating student.");
                return StatusCode(500, "Internal server error.");
            }
        }


     
        [HttpGet]
        public async Task<ActionResult<IEnumerable<StudentDTOs>>> GetStudents()
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for GetStudents.");
                return BadRequest("MODEL IS NOT VALID"); // Return validation errors
            }

            try
            {
                var students = await _studentRepository.GetAllStudentsAsync();
                var studentDTOs = students.Select(student => student.ToStudentDTOs()).ToList();
                _logger.LogInformation("Retrieved {Count} students.", studentDTOs.Count);
                return Ok(studentDTOs);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving students.");
                return StatusCode(500, "Internal server error.");
            }
        }


     
        [HttpGet("{studentId}")]
        public async Task<ActionResult<StudentDTOs>> GetStudent(string studentId)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for GetStudent with ID: {StudentId}", studentId);
                return BadRequest(ModelState);
            }

            try
            {
                var student = await _studentRepository.GetStudentByIdAsync(studentId);
                if (student == null)
                {
                    _logger.LogInformation("Student with ID {StudentId} not found.", studentId);
                    return NotFound();
                }
                var studentDTO = student.ToStudentDTOs();
                return Ok(studentDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while retrieving student with ID: {StudentId}", studentId);
                return StatusCode(500, "Internal server error.");
            }
        }


        [HttpPut("{studentId}")]
        public async Task<IActionResult> PutStudent(string studentId, UpdateStudentRequestDTOs updateStudentDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateStudentRequestDTOs with ID: {StudentId}", studentId);
                return BadRequest(ModelState); // Return validation errors
            }

            if (studentId != updateStudentDto.StudentId)
            {
                _logger.LogWarning("Student ID mismatch. Provided: {ProvidedId}, Expected: {ExpectedId}", updateStudentDto.StudentId, studentId);
                return BadRequest("Student ID mismatch.");
            }

            try
            {
                var student = await _studentRepository.GetStudentByIdAsync(studentId);
                if (student == null)
                {
                    _logger.LogInformation("Student with ID {StudentId} not found for update.", studentId);
                    return NotFound();
                }

                student.Name = updateStudentDto.Name;
                student.Gender = updateStudentDto.Gender;
                student.Seniority = updateStudentDto.Seniority;
                student.Department = updateStudentDto.Department;

                await _studentRepository.UpdateStudentAsync(student);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating student with ID: {StudentId}", studentId);
                return StatusCode(500, "Internal server error.");
            }
        }


        [HttpDelete("{studentId}")]
        public async Task<IActionResult> DeleteStudent(string studentId)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for DeleteStudent with ID: {StudentId}", studentId);
                return BadRequest(ModelState); // Return validation errors
            }

            try
            {
                var student = await _studentRepository.GetStudentByIdAsync(studentId);
                if (student == null)
                {
                    _logger.LogInformation("Student with ID {StudentId} not found for deletion.", studentId);
                    return NotFound();
                }

                await _studentRepository.DeleteStudentAsync(studentId);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting student with ID: {StudentId}", studentId);
                return StatusCode(500, "Internal server error.");
            }
        }
    }
}
