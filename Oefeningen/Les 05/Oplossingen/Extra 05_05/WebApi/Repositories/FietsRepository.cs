using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class FietsRepository : IFietsRepository
{
    private readonly FietsverhuurContext _context;

    public FietsRepository(FietsverhuurContext context)
    {
        _context = context;
    }

    public async Task<List<Fiets>> GetAllAsync()
    {
        return await _context.Fietsen
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Fiets?> GetByIdAsync(int id)
    {
        return await _context.Fietsen.FindAsync(id);
    }

    public async Task<Fiets> CreateAsync(Fiets fiets)
    {
        // het hoogste Id + 1, of 1 in een lege tabel
        fiets.Id = (await _context.Fietsen.MaxAsync(x => (int?)x.Id) ?? 0) + 1;
        fiets.IsBeschikbaar = true;

        _context.Fietsen.Add(fiets);
        await _context.SaveChangesAsync();

        return fiets;
    }

    public async Task UpdateAsync(int id, Fiets fiets)
    {
        Fiets? bestaand = await _context.Fietsen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.Type = fiets.Type;
        bestaand.Framemaat = fiets.Framemaat;
        bestaand.PrijsPerDag = fiets.PrijsPerDag;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Fiets? bestaand = await _context.Fietsen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Fietsen.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task SetBeschikbaarAsync(int id, bool isBeschikbaar)
    {
        Fiets? bestaand = await _context.Fietsen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.IsBeschikbaar = isBeschikbaar;
        await _context.SaveChangesAsync();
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
}
