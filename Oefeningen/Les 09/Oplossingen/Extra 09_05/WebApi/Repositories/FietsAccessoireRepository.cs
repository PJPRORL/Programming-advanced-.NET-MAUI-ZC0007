using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class FietsAccessoireRepository : GenericRepository<FietsAccessoire>, IFietsAccessoireRepository
{
    public FietsAccessoireRepository(FietsverhuurContext context) : base(context)
    {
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
    }

    public async Task<double> GetUitrustingsPrijsAsync(int fietsId)
    {
        // prijs is een decimal en aantal een double: C# vraagt dat je zelf kiest
        return await _context.FietsAccessoires
            .Where(x => x.FietsId == fietsId)
            .SumAsync(x => (double)x.Accessoire!.PrijsPerDag * x.Aantal);
    }

    public async Task<List<FietsAccessoire>> GetByAccessoireIdAsync(int accessoireId)
    {
        return await _context.FietsAccessoires
            .Where(x => x.AccessoireId == accessoireId)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<bool> HoortBijVerhuurdeFietsAsync(int accessoireId)
    {
        // via de navigation property naar de fiets: één query, met een join
        return await _context.FietsAccessoires
            .AnyAsync(x => x.AccessoireId == accessoireId && !x.Fiets!.IsBeschikbaar);
    }

    public async Task<FietsAccessoire?> GetKoppelingMetDetailsAsync(int id)
    {
        return await _context.FietsAccessoires
            .Include(x => x.Fiets)
            .Include(x => x.Accessoire)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}
