using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class TechniekerRepository : GenericRepository<Technieker>, ITechniekerRepository
{
    public TechniekerRepository(HerstelplaatsContext context) : base(context)
    {
    }

    public async Task<Technieker?> GetTechniekerMetHerstellingenAsync(int techniekerId)
    {
        return await _context.Techniekers
            .Include(x => x.Herstellingen!)
                .ThenInclude(h => h.HerstelOnderdelen!)
                    .ThenInclude(ho => ho.Onderdeel)
            .FirstOrDefaultAsync(x => x.Id == techniekerId);
    }
}
