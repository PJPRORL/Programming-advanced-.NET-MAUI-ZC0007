using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class BehuizingRepository : IBehuizingRepository
{
    private readonly VentilatorContext _context;

    public BehuizingRepository(VentilatorContext context)
    {
        _context = context;
    }

    public async Task<List<Behuizing>> GetAllAsync()
    {
        return await _context.Behuizingen
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Behuizing?> GetByIdAsync(int id)
    {
        return await _context.Behuizingen.FindAsync(id);
    }

    public async Task<List<Compatibiliteit>> GetCompatibiliteitenAsync(int behuizingId)
    {
        return await _context.Compatibiliteiten
            .AsNoTracking()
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
}
