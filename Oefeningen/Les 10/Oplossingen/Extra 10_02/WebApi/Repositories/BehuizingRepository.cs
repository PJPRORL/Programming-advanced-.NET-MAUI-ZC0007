using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class BehuizingRepository : GenericRepository<Behuizing>, IBehuizingRepository
{
    public BehuizingRepository(VentilatorContext context) : base(context)
    {
    }

    public async Task<List<Compatibiliteit>> GetCompatibiliteitenAsync(int behuizingId)
    {
        return await _context.Compatibiliteiten
            .Where(x => x.BehuizingId == behuizingId)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<double> GetVolPrijsAsync(int behuizingId)
    {
        // via de navigation property naar de prijs: EF Core maakt er een join van
        double som = await _context.Compatibiliteiten
            .Where(x => x.BehuizingId == behuizingId)
            .SumAsync(x => x.Ventilator!.Prijs * x.AantalPlaatsen);

        return Math.Round(som, 2);
    }

    public async Task<Behuizing?> GetBehuizingMetVentilatorenAsync(int id)
    {
        return await _context.Behuizingen
            .Include(x => x.Compatibiliteiten!)
                .ThenInclude(c => c.Ventilator)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}
