using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class VentilatorRepository : GenericRepository<Ventilator>, IVentilatorRepository
{
    public VentilatorRepository(VentilatorContext context) : base(context)
    {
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

    public async Task<Ventilator?> GetVentilatorMetBehuizingenAsync(int id)
    {
        return await _context.Ventilatoren
            .Include(x => x.Compatibiliteiten!)
                .ThenInclude(c => c.Behuizing)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}
