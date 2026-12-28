using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class WijzigingRepository : IWijzigingRepository
{
    private readonly VentilatorContext _context;

    public WijzigingRepository(VentilatorContext context)
    {
        _context = context;
    }

    public async Task<Wijziging> CreateAsync(Wijziging wijziging)
    {
        _context.Wijzigingen.Add(wijziging);
        await _context.SaveChangesAsync();

        return wijziging;
    }

    public async Task<List<Wijziging>> GetAllAsync()
    {
        return await _context.Wijzigingen
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<int> CountByActieAsync(string actie)
    {
        return await _context.Wijzigingen
            .CountAsync(x => x.Actie.ToLower() == actie.ToLower());
    }
}
