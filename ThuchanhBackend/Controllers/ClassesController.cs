using Microsoft.AspNetCore.Mvc;
using ThuchanhBackend.Application.DTOs;
using ThuchanhBackend.Application.Interfaces;

namespace ThuchanhBackend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClassesController : ControllerBase
{
    private readonly IClassService _classService;

    public ClassesController(IClassService classService)
    {
        _classService = classService;
    }

    /// <summary>
    /// Get all classes
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ClassDto>>> GetAllClasses()
    {
        var classes = await _classService.GetAllClassesAsync();
        return Ok(classes);
    }

    /// <summary>
    /// Get class by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ClassDto>> GetClassById(int id)
    {
        var classDto = await _classService.GetClassByIdAsync(id);
        if (classDto == null)
            return NotFound(new { message = $"Class with ID {id} not found" });

        return Ok(classDto);
    }

    /// <summary>
    /// Create new class
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ClassDto>> CreateClass(CreateClassDto createClassDto)
    {
        var createdClass = await _classService.CreateClassAsync(createClassDto);
        return CreatedAtAction(nameof(GetClassById), new { id = createdClass.Id }, createdClass);
    }
}