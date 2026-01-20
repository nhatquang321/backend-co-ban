using ThuchanhBackend.Domain.Entities;

namespace ThuchanhBackend.Infrastructure.Interfaces;

public interface IClassRepository
{
    Task<IEnumerable<Class>> GetAllAsync();
    Task<Class?> GetByIdAsync(int id);
    Task<Class> AddAsync(Class @class);
    Task<bool> ExistsAsync(int id);
}