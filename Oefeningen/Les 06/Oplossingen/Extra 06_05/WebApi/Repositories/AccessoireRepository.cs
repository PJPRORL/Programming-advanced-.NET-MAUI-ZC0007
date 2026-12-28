using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class AccessoireRepository : IAccessoireRepository
{
    private readonly FietsverhuurContext _context;

    public AccessoireRepository(FietsverhuurContext context)
    {
        _context = context;
    }

    public async Task<List<Accessoire>> GetAllAsync()
    {
        return await _context.Accessoires
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Accessoire?> GetByIdAsync(int id)
    {
        return await _context.Accessoires.FindAsync(id);
    }
}
