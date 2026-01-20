using ThuchanhBackend.Application.DTOs;
using ThuchanhBackend.Application.Interfaces;
using ThuchanhBackend.Domain.Entities;
using ThuchanhBackend.Infrastructure.Interfaces;

namespace ThuchanhBackend.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _studentRepository;
    private readonly IClassRepository _classRepository;

    public StudentService(IStudentRepository studentRepository, IClassRepository classRepository)
    {
        _studentRepository = studentRepository;
        _classRepository = classRepository;
    }

    public async Task<IEnumerable<StudentDto>> GetAllStudentsAsync()
    {
        var students = await _studentRepository.GetAllAsync();
        return students.Select(s => new StudentDto
        {
            Id = s.Id,
            FullName = s.FullName,
            Email = s.Email,
            DateOfBirth = s.DateOfBirth,
            ClassId = s.ClassId,
            ClassName = s.Class?.Name
        });
    }

    public async Task<StudentDto?> GetStudentByIdAsync(int id)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student == null)
            return null;

        return new StudentDto
        {
            Id = student.Id,
            FullName = student.FullName,
            Email = student.Email,
            DateOfBirth = student.DateOfBirth,
            ClassId = student.ClassId,
            ClassName = student.Class?.Name
        };
    }

    public async Task<StudentDto> CreateStudentAsync(CreateStudentDto createStudentDto)
    {
        var student = new Student
        {
            FullName = createStudentDto.FullName,
            Email = createStudentDto.Email,
            DateOfBirth = createStudentDto.DateOfBirth,
            ClassId = createStudentDto.ClassId
        };

        var createdStudent = await _studentRepository.AddAsync(student);
        var classEntity = await _classRepository.GetByIdAsync(createdStudent.ClassId);

        return new StudentDto
        {
            Id = createdStudent.Id,
            FullName = createdStudent.FullName,
            Email = createdStudent.Email,
            DateOfBirth = createdStudent.DateOfBirth,
            ClassId = createdStudent.ClassId,
            ClassName = classEntity?.Name
        };
    }

    public async Task<StudentDto?> UpdateStudentAsync(int id, UpdateStudentDto updateStudentDto)
    {
        var student = await _studentRepository.GetByIdAsync(id);
        if (student == null)
            return null;

        student.FullName = updateStudentDto.FullName;
        student.Email = updateStudentDto.Email;
        student.DateOfBirth = updateStudentDto.DateOfBirth;
        student.ClassId = updateStudentDto.ClassId;

        var updatedStudent = await _studentRepository.UpdateAsync(student);
        var classEntity = await _classRepository.GetByIdAsync(updatedStudent.ClassId);

        return new StudentDto
        {
            Id = updatedStudent.Id,
            FullName = updatedStudent.FullName,
            Email = updatedStudent.Email,
            DateOfBirth = updatedStudent.DateOfBirth,
            ClassId = updatedStudent.ClassId,
            ClassName = classEntity?.Name
        };
    }

    public async Task<bool> DeleteStudentAsync(int id)
    {
        return await _studentRepository.DeleteAsync(id);
    }
}