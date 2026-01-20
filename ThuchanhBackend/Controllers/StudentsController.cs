using Microsoft.AspNetCore.Mvc;
using ThuchanhBackend.Application.DTOs;
using ThuchanhBackend.Application.Interfaces;

namespace ThuchanhBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    /// <summary>
    /// Get all students
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentDto>>> GetAllStudents()
    {
        var students = await _studentService.GetAllStudentsAsync();
        return Ok(students);
    }

    /// <summary>
    /// Get student by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentDto>> GetStudentById(int id)
    {
        var student = await _studentService.GetStudentByIdAsync(id);
        if (student == null)
            return NotFound(new { message = $"Student with ID {id} not found" });

        return Ok(student);
    }

    /// <summary>
    /// Create new student
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<StudentDto>> CreateStudent(CreateStudentDto createStudentDto)
    {
        var createdStudent = await _studentService.CreateStudentAsync(createStudentDto);
        return CreatedAtAction(nameof(GetStudentById), new { id = createdStudent.Id }, createdStudent);
    }

    /// <summary>
    /// Update student
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<StudentDto>> UpdateStudent(int id, UpdateStudentDto updateStudentDto)
    {
        var updatedStudent = await _studentService.UpdateStudentAsync(id, updateStudentDto);
        if (updatedStudent == null)
            return NotFound(new { message = $"Student with ID {id} not found" });

        return Ok(updatedStudent);
    }

    /// <summary>
    /// Delete student
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteStudent(int id)
    {
        var result = await _studentService.DeleteStudentAsync(id);
        if (!result)
            return NotFound(new { message = $"Student with ID {id} not found" });

        return NoContent();
    }
}