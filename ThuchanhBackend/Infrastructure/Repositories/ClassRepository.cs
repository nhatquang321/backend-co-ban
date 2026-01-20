using Microsoft.EntityFrameworkCore;
using ThuchanhBackend.Domain.Entities;
using ThuchanhBackend.Infrastructure.Data;
using ThuchanhBackend.Infrastructure.Interfaces;

namespace ThuchanhBackend.Infrastructure.Repositories;

public class ClassRepository : IClassRepository
{
    private readonly ApplicationDbContext _context;

    public ClassRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Class>> GetAllAsync()
    {
        return await _context.Classes.ToListAsync();
    }

    public async Task<Class?> GetByIdAsync(int id)
    {
        return await _context.Classes
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Class> AddAsync(Class @class)
    {
        _context.Classes.Add(@class);
        await _context.SaveChangesAsync();
        return @class;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Classes.AnyAsync(c => c.Id == id);
    }
}