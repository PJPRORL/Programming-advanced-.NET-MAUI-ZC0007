using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class VerblijfRepository : IVerblijfRepository
{
    private readonly AsielContext _context;

    public VerblijfRepository(AsielContext context)
    {
        _context = context;
    }

    public async Task<List<Verblijf>> GetAllAsync()
    {
        return await _context.Verblijven
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Verblijf?> GetByIdAsync(int id)
    {
        return await _context.Verblijven.FindAsync(id);
    }

    public async Task<Verblijf> CreateAsync(Verblijf verblijf)
    {
        verblijf.Id = (await _context.Verblijven.MaxAsync(x => (int?)x.Id) ?? 0) + 1;

        _context.Verblijven.Add(verblijf);
        await _context.SaveChangesAsync();

        return verblijf;
    }

    public async Task DeleteAsync(int id)
    {
        Verblijf? bestaand = await _context.Verblijven.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Verblijven.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Dier>> GetDierenAsync(int verblijfId)
    {
        return await _context.Dieren
            .AsNoTracking()
            .Where(x => x.VerblijfId == verblijfId)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<int> CountDierenAsync(int verblijfId)
    {
        return await _context.Dieren.CountAsync(x => x.VerblijfId == verblijfId);
    }

    public async Task<bool> HeeftDierenAsync(int verblijfId)
    {
        return await _context.Dieren.AnyAsync(x => x.VerblijfId == verblijfId);
    }
}
