using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class LeverancierRepository : GenericRepository<Leverancier>, ILeverancierRepository
{
    public LeverancierRepository(ArtikelContext context) : base(context)
    {
    }

    public async Task<Leverancier?> GetLeverancierMetArtikelenAsync(int id)
    {
        return await _context.Leveranciers
            .Include(x => x.Artikelen)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Leverancier>> GetLeveranciersMetArtikelenAsync()
    {
        return await _context.Leveranciers
            .Include(x => x.Artikelen)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }
}
