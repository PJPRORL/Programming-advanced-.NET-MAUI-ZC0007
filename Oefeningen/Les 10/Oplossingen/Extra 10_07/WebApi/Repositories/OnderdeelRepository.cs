using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class OnderdeelRepository : GenericRepository<Onderdeel>, IOnderdeelRepository
{
    public OnderdeelRepository(HerstelplaatsContext context) : base(context)
    {
    }

    public async Task<bool> WordtGebruiktAsync(int onderdeelId)
    {
        return await _context.HerstelOnderdelen.AnyAsync(x => x.OnderdeelId == onderdeelId);
    }
}
