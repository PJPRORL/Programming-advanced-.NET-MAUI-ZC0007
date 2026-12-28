using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class CompatibiliteitRepository : ICompatibiliteitRepository
{
    private readonly VentilatorContext _context;

    public CompatibiliteitRepository(VentilatorContext context)
    {
        _context = context;
    }

    public async Task<Compatibiliteit?> GetByIdAsync(int id)
    {
        return await _context.Compatibiliteiten.FindAsync(id);
    }

    public async Task<Compatibiliteit> CreateAsync(Compatibiliteit compatibiliteit)
    {
        compatibiliteit.Id = 0;

        _context.Compatibiliteiten.Add(compatibiliteit);
        await _context.SaveChangesAsync();

        return compatibiliteit;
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

        await _context.SaveChangesAsync();
    }
}
