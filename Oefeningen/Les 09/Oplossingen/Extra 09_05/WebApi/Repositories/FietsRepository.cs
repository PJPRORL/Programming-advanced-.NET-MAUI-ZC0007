using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class FietsRepository : GenericRepository<Fiets>, IFietsRepository
{
    public FietsRepository(FietsverhuurContext context) : base(context)
    {
    }

    public async Task SetBeschikbaarAsync(int id, bool isBeschikbaar)
    {
        Fiets? bestaand = await _context.Fietsen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.IsBeschikbaar = isBeschikbaar;
    }

    public async Task<List<Fiets>> GetBeschikbaarAsync()
    {
        return await _context.Fietsen
            .Where(x => x.IsBeschikbaar)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<List<string>> GetTypesAsync()
    {
        return await _context.Fietsen
            .Select(x => x.Type)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
    }

    public async Task<List<Fiets>> GetSortedByPrijsAsync(bool descending)
    {
        IQueryable<Fiets> query = _context.Fietsen;

        // ThenBy: bij een gelijke waarde komt het kleinste Id eerst
        query = descending
            ? query.OrderByDescending(x => x.PrijsPerDag).ThenBy(x => x.Id)
            : query.OrderBy(x => x.PrijsPerDag).ThenBy(x => x.Id);

        return await query.ToListAsync();
    }

    public async Task<int> CountBeschikbaarAsync()
    {
        return await _context.Fietsen.CountAsync(x => x.IsBeschikbaar);
    }

    public async Task<double> GetGemiddeldePrijsAsync()
    {
        if (!await _context.Fietsen.AnyAsync())
        {
            return 0;
        }

        return await _context.Fietsen.AverageAsync(x => x.PrijsPerDag);
    }

    public async Task<double> GetLaagstePrijsAsync()
    {
        if (!await _context.Fietsen.AnyAsync())
        {
            return 0;
        }

        return await _context.Fietsen.MinAsync(x => x.PrijsPerDag);
    }

    public async Task<double> GetHoogstePrijsAsync()
    {
        if (!await _context.Fietsen.AnyAsync())
        {
            return 0;
        }

        return await _context.Fietsen.MaxAsync(x => x.PrijsPerDag);
    }

    public async Task<Fiets?> GetFietsMetUitrustingAsync(int id)
    {
        return await _context.Fietsen
            .Include(x => x.FietsAccessoires!)
                .ThenInclude(fa => fa.Accessoire)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}
