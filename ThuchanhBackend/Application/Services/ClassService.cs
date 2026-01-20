using ThuchanhBackend.Application.DTOs;
using ThuchanhBackend.Application.Interfaces;
using ThuchanhBackend.Domain.Entities;
using ThuchanhBackend.Infrastructure.Interfaces;

namespace ThuchanhBackend.Application.Services;

public class ClassService : IClassService
{
    private readonly IClassRepository _classRepository;

    public ClassService(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    public async Task<IEnumerable<ClassDto>> GetAllClassesAsync()
    {
        var classes = await _classRepository.GetAllAsync();
        return classes.Select(c => new ClassDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description
        });
    }

    public async Task<ClassDto?> GetClassByIdAsync(int id)
    {
        var @class = await _classRepository.GetByIdAsync(id);
        if (@class == null)
            return null;

        return new ClassDto
        {
            Id = @class.Id,
            Name = @class.Name,
            Description = @class.Description
        };
    }

    public async Task<ClassDto> CreateClassAsync(CreateClassDto createClassDto)
    {
        var @class = new Class
        {
            Name = createClassDto.Name,
            Description = createClassDto.Description
        };

        var createdClass = await _classRepository.AddAsync(@class);

        return new ClassDto
        {
            Id = createdClass.Id,
            Name = createdClass.Name,
            Description = createdClass.Description
        };
    }
}