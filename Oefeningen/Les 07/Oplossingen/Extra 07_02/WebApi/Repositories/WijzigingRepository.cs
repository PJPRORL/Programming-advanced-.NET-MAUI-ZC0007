using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class WijzigingRepository : GenericRepository<Wijziging>, IWijzigingRepository
{
    public WijzigingRepository(VentilatorContext context) : base(context)
    {
    }

    public async Task<int> CountByActieAsync(string actie)
    {
        return await _context.Wijzigingen
            .CountAsync(x => x.Actie.ToLower() == actie.ToLower());
    }

    public async Task<List<Wijziging>> GetHistoriekAsync()
    {
        return await _context.Wijzigingen
            .OrderBy(x => x.Id)
            .ToListAsync();
    }
}
