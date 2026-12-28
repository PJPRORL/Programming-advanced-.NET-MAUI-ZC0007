using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class DierRepository : GenericRepository<Dier>, IDierRepository
{
    public DierRepository(AsielContext context) : base(context)
    {
    }

    public async Task<List<Dier>> GetBySoortAsync(string soort)
    {
        return await _context.Dieren
            .Where(x => x.Soort.ToLower() == soort.ToLower())
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<List<Dier>> GetJongAsync()
    {
        return await _context.Dieren
            .Where(x => x.LeeftijdInJaren < 2)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<List<Dier>> ZoekAsync(string tekst)
    {
        return await _context.Dieren
            .Where(x => x.Naam.ToLower().Contains(tekst.ToLower()))
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<List<string>> GetSoortenAsync()
    {
        return await _context.Dieren
            .Select(x => x.Soort)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
    }

    public async Task<List<Dier>> GetSortedByLeeftijdAsync(bool descending)
    {
        IQueryable<Dier> query = _context.Dieren;

        // ThenBy: bij een gelijke waarde komt het kleinste Id eerst
        query = descending
            ? query.OrderByDescending(x => x.LeeftijdInJaren).ThenBy(x => x.Id)
            : query.OrderBy(x => x.LeeftijdInJaren).ThenBy(x => x.Id);

        return await query.ToListAsync();
    }

    public async Task<int> CountBySoortAsync(string soort)
    {
        return await _context.Dieren.CountAsync(x => x.Soort.ToLower() == soort.ToLower());
    }

    public async Task<bool> HasAnyWithSoortAsync(string soort)
    {
        return await _context.Dieren.AnyAsync(x => x.Soort.ToLower() == soort.ToLower());
    }

    public async Task<double> GetGemiddeldeLeeftijdAsync()
    {
        if (!await _context.Dieren.AnyAsync())
        {
            return 0;
        }

        return await _context.Dieren.AverageAsync(x => x.LeeftijdInJaren);
    }

    public async Task<double> GetGemiddeldeLeeftijdBySoortAsync(string soort)
    {
        if (!await HasAnyWithSoortAsync(soort))
        {
            return 0;
        }

        return await _context.Dieren
            .Where(x => x.Soort.ToLower() == soort.ToLower())
            .AverageAsync(x => x.LeeftijdInJaren);
    }

    public async Task<int> GetJongsteLeeftijdAsync()
    {
        if (!await _context.Dieren.AnyAsync())
        {
            return 0;
        }

        return await _context.Dieren.MinAsync(x => x.LeeftijdInJaren);
    }

    public async Task<int> GetOudsteLeeftijdAsync()
    {
        if (!await _context.Dieren.AnyAsync())
        {
            return 0;
        }

        return await _context.Dieren.MaxAsync(x => x.LeeftijdInJaren);
    }

    public async Task<List<Dier>> GetByVerblijfAsync(int verblijfId)
    {
        return await _context.Dieren
            .Where(x => x.VerblijfId == verblijfId)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<int> CountByVerblijfAsync(int verblijfId)
    {
        return await _context.Dieren.CountAsync(x => x.VerblijfId == verblijfId);
    }

    public async Task<bool> HasAnyInVerblijfAsync(int verblijfId)
    {
        return await _context.Dieren.AnyAsync(x => x.VerblijfId == verblijfId);
    }

    public async Task<Dier?> GetDierMetVerblijfAsync(int id)
    {
        return await _context.Dieren
            .Include(x => x.Verblijf)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}
