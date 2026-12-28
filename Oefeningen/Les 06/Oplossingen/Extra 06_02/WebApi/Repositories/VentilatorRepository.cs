using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class VentilatorRepository : IVentilatorRepository
{
    private readonly VentilatorContext _context;

    public VentilatorRepository(VentilatorContext context)
    {
        _context = context;
    }

    public async Task<List<Ventilator>> GetAllAsync()
    {
        return await _context.Ventilatoren
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Ventilator?> GetByIdAsync(int id)
    {
        return await _context.Ventilatoren.FindAsync(id);
    }

    public async Task<Ventilator> CreateAsync(Ventilator ventilator)
    {
        // 0: de database kiest het Id
        ventilator.Id = 0;

        _context.Ventilatoren.Add(ventilator);
        await _context.SaveChangesAsync();

        return ventilator;
    }

    public async Task UpdateAsync(int id, Ventilator ventilator)
    {
        Ventilator? bestaand = await _context.Ventilatoren.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.Merk = ventilator.Merk;
        bestaand.AfmetingInMm = ventilator.AfmetingInMm;
        bestaand.Verlichting = ventilator.Verlichting;
        bestaand.Prijs = ventilator.Prijs;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Ventilator? bestaand = await _context.Ventilatoren.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Ventilatoren.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<double> GetGemiddeldePrijsAsync()
    {
        if (!await _context.Ventilatoren.AnyAsync())
        {
            return 0;
        }

        return await _context.Ventilatoren.AverageAsync(x => x.Prijs);
    }

    public async Task<double> GetLaagstePrijsAsync()
    {
        if (!await _context.Ventilatoren.AnyAsync())
        {
            return 0;
        }

        return await _context.Ventilatoren.MinAsync(x => x.Prijs);
    }

    public async Task<double> GetHoogstePrijsAsync()
    {
        if (!await _context.Ventilatoren.AnyAsync())
        {
            return 0;
        }

        return await _context.Ventilatoren.MaxAsync(x => x.Prijs);
    }

    public async Task<double> GetGemiddeldePrijsByVerlichtingAsync(string verlichting)
    {
        IQueryable<Ventilator> query = _context.Ventilatoren
            .Where(x => x.Verlichting.ToLower() == verlichting.ToLower());

        if (!await query.AnyAsync())
        {
            return 0;
        }

        return await query.AverageAsync(x => x.Prijs);
    }
}
