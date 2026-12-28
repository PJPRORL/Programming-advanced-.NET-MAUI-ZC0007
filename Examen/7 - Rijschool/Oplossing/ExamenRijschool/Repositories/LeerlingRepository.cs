using Microsoft.EntityFrameworkCore;
using ExamenRijschool.Data;
using ExamenRijschool.Models;

namespace ExamenRijschool.Repositories;

public class LeerlingRepository : GenericRepository<Leerling>, ILeerlingRepository
{
    public LeerlingRepository(RijschoolContext context) : base(context)
    {
    }

    public async Task<List<Leerling>> GetAlleMetInstructeurAsync()
    {
        return await _context.Leerlingen
            .Include(l => l.Instructeur)
            .OrderBy(l => l.Id)
            .ToListAsync();
    }

    public async Task<Leerling?> GetMetInstructeurAsync(int id)
    {
        return await _context.Leerlingen
            .Include(l => l.Instructeur)
            .FirstOrDefaultAsync(l => l.Id == id);
    }

    public async Task<List<Leerling>> GetByNaamAsync(string naam)
    {
        return await _context.Leerlingen
            .Include(l => l.Instructeur)
            .Where(l => l.Naam.ToLower() == naam.ToLower())
            .OrderBy(l => l.Id)
            .ToListAsync();
    }
}
