using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class ConcertRepository : IConcertRepository
{
    private readonly ConcertzaalContext _context;

    public ConcertRepository(ConcertzaalContext context)
    {
        _context = context;
    }

    public async Task<List<Concert>> GetAllAsync()
    {
        return await _context.Concerten
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Concert?> GetByIdAsync(int id)
    {
        return await _context.Concerten.FindAsync(id);
    }

    public async Task<Concert> CreateAsync(Concert concert)
    {
        concert.Id = (await _context.Concerten.MaxAsync(x => (int?)x.Id) ?? 0) + 1;

        _context.Concerten.Add(concert);
        await _context.SaveChangesAsync();

        return concert;
    }

    public async Task DeleteAsync(int id)
    {
        Concert? bestaand = await _context.Concerten.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Concerten.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HeeftTicketsAsync(int concertId)
    {
        return await _context.Tickets.AnyAsync(x => x.ConcertId == concertId);
    }

    public async Task<List<Ticket>> GetTicketsAsync(int concertId)
    {
        return await _context.Tickets
            .AsNoTracking()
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
}
