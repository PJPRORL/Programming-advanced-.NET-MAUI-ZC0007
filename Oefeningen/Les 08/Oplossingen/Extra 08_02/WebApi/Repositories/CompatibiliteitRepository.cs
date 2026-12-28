using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class CompatibiliteitRepository : GenericRepository<Compatibiliteit>, ICompatibiliteitRepository
{
    public CompatibiliteitRepository(VentilatorContext context) : base(context)
    {
    }

    public async Task<bool> BestaatKoppelingAsync(int behuizingId, int ventilatorId)
    {
        return await _context.Compatibiliteiten.AnyAsync(x => x.BehuizingId == behuizingId && x.VentilatorId == ventilatorId);
    }

    public async Task<bool> HeeftKoppelingenAsync(int ventilatorId)
    {
        return await _context.Compatibiliteiten.AnyAsync(x => x.VentilatorId == ventilatorId);
    }

    public async Task VerplaatsAsync(int oudeVentilatorId, int nieuweVentilatorId)
    {
        List<Compatibiliteit> koppelingen = await _context.Compatibiliteiten
            .Where(x => x.VentilatorId == oudeVentilatorId)
            .ToListAsync();

        foreach (Compatibiliteit koppeling in koppelingen)
        {
            koppeling.VentilatorId = nieuweVentilatorId;
        }
    }

    public async Task<Compatibiliteit?> GetCompatibiliteitMetDetailsAsync(int id)
    {
        return await _context.Compatibiliteiten
            .Include(x => x.Behuizing)
            .Include(x => x.Ventilator)
            .FirstOrDefaultAsync(x => x.Id == id);
    }
}
