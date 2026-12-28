using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class FietsAccessoireRepository : IFietsAccessoireRepository
{
    private readonly FietsverhuurContext _context;

    public FietsAccessoireRepository(FietsverhuurContext context)
    {
        _context = context;
    }

    public async Task<FietsAccessoire?> GetByIdAsync(int id)
    {
        return await _context.FietsAccessoires.FindAsync(id);
    }

    public async Task<FietsAccessoire> CreateAsync(FietsAccessoire fietsAccessoire)
    {
        fietsAccessoire.Id = (await _context.FietsAccessoires.MaxAsync(x => (int?)x.Id) ?? 0) + 1;

        _context.FietsAccessoires.Add(fietsAccessoire);
        await _context.SaveChangesAsync();

        return fietsAccessoire;
    }

    public async Task<List<FietsAccessoire>> GetByFietsIdAsync(int fietsId)
    {
        return await _context.FietsAccessoires
            .Where(x => x.FietsId == fietsId)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<bool> BestaatKoppelingAsync(int fietsId, int accessoireId)
    {
        return await _context.FietsAccessoires.AnyAsync(x => x.FietsId == fietsId && x.AccessoireId == accessoireId);
    }

    public async Task<bool> HeeftKoppelingenAsync(int fietsId)
    {
        return await _context.FietsAccessoires.AnyAsync(x => x.FietsId == fietsId);
    }

    public async Task VerplaatsAsync(int oudeFietsId, int nieuweFietsId)
    {
        List<FietsAccessoire> koppelingen = await GetByFietsIdAsync(oudeFietsId);

        foreach (FietsAccessoire koppeling in koppelingen)
        {
            koppeling.FietsId = nieuweFietsId;
        }

        await _context.SaveChangesAsync();
    }

    public async Task<double> GetUitrustingsPrijsAsync(int fietsId)
    {
        // prijs is een decimal en aantal een double: C# vraagt dat je zelf kiest
        return await _context.FietsAccessoires
            .Where(x => x.FietsId == fietsId)
            .SumAsync(x => (double)x.Accessoire!.PrijsPerDag * x.Aantal);
    }
}
