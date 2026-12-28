using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class VerblijfRepository : GenericRepository<Verblijf>, IVerblijfRepository
{
    public VerblijfRepository(AsielContext context) : base(context)
    {
    }

    public async Task<Verblijf?> GetVerblijfMetDierenAsync(int id)
    {
        return await _context.Verblijven
            .Include(x => x.Dieren)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Verblijf>> GetVerblijvenMetDierenAsync()
    {
        return await _context.Verblijven
            .Include(x => x.Dieren)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }
}
