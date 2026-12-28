using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class ConcertRepository : GenericRepository<Concert>, IConcertRepository
{
    public ConcertRepository(ConcertzaalContext context) : base(context)
    {
    }

    public async Task<bool> HeeftTicketsAsync(int concertId)
    {
        return await _context.Tickets.AnyAsync(x => x.ConcertId == concertId);
    }

    public async Task<List<Ticket>> GetTicketsAsync(int concertId)
    {
        return await _context.Tickets
            .Where(x => x.ConcertId == concertId)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<double> GetOpbrengstAsync(int concertId)
    {
        return await _context.Tickets
            .Where(x => x.ConcertId == concertId && !x.IsGeannuleerd)
            .SumAsync(x => x.Prijs);
    }

    public async Task<Concert?> GetConcertMetTicketsAsync(int id)
    {
        return await _context.Concerten
            .Include(x => x.Tickets)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Concert>> GetConcertenVanJaarAsync(int jaar)
    {
        return await _context.Concerten
            .Where(x => x.Datum.Year == jaar)
            .Include(x => x.Tickets)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<int> AantalVerkochteTicketsAsync(int concertId)
    {
        return await _context.Tickets.CountAsync(x => x.ConcertId == concertId && !x.IsGeannuleerd);
    }
}
