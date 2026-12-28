using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class BestellingRepository : GenericRepository<Bestelling>, IBestellingRepository
{
    public BestellingRepository(FietsCatalogusContext context) : base(context)
    {
    }

    public async Task<Bestelling?> GetBestellingMetKlantAsync(int id)
    {
        // Include: haal de klant mee op, in dezelfde query
        return await _context.Bestellingen
            .Include(b => b.Klant)
            .FirstOrDefaultAsync(b => b.Id == id);
    }
}
