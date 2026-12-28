using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class TicketRepository : GenericRepository<Ticket>, ITicketRepository
{
    public TicketRepository(ConcertzaalContext context) : base(context)
    {
    }

    // één plaats waar staat wat "geldig" betekent
    private IQueryable<Ticket> Geldige()
    {
        return _context.Tickets.Where(t => !t.IsGeannuleerd);
    }

    public async Task<List<Ticket>> GetGeldigeAsync()
    {
        return await Geldige()
            .OrderBy(t => t.Id)
            .ToListAsync();
    }

    public async Task AnnuleerAsync(int id)
    {
        await ZetGeannuleerdAsync(id, true);
    }

    public async Task HerstelAsync(int id)
    {
        await ZetGeannuleerdAsync(id, false);
    }

    private async Task ZetGeannuleerdAsync(int id, bool isGeannuleerd)
    {
        Ticket? bestaand = await _context.Tickets.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.IsGeannuleerd = isGeannuleerd;
    }

    public async Task VerhuisAsync(int id, int rij, int stoel)
    {
        Ticket? bestaand = await _context.Tickets.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.Rij = rij;
        bestaand.Stoel = stoel;
    }

    public async Task<bool> IsPlaatsBezetAsync(int concertId, int rij, int stoel, int behalveId)
    {
        return await Geldige()
            .AnyAsync(t => t.ConcertId == concertId && t.Rij == rij && t.Stoel == stoel && t.Id != behalveId);
    }

    public async Task<double> GetOpbrengstAsync()
    {
        double som = await Geldige().SumAsync(t => t.Prijs);

        return Math.Round(som, 2);
    }

    public async Task<List<Ticket>> GetByRijAsync(int rij)
    {
        return await Geldige()
            .Where(t => t.Rij == rij)
            .OrderBy(t => t.Stoel)
        .ThenBy(t => t.Id)
            .ToListAsync();
    }

    public async Task<int> CountByRijAsync(int rij)
    {
        return await Geldige().CountAsync(t => t.Rij == rij);
    }

    public async Task<double> GetGemiddeldePrijsAsync()
    {
        if (!await Geldige().AnyAsync())
        {
            return 0;
        }

        return await Geldige().AverageAsync(t => t.Prijs);
    }

    public async Task<List<Ticket>> GetSortedByPrijsAsync(bool descending)
    {
        if (descending)
        {
            return await Geldige()
                .OrderByDescending(t => t.Prijs)
                .ThenBy(t => t.Id)
                .ToListAsync();
        }

        return await Geldige()
            .OrderBy(t => t.Prijs)
            .ThenBy(t => t.Id)
            .ToListAsync();
    }

    public async Task<Ticket?> GetGeldigByIdAsync(int id)
    {
        return await Geldige().FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Ticket?> GetGeldigTicketMetConcertAsync(int id)
    {
        return await _context.Tickets
            .Include(x => x.Concert)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsGeannuleerd);
    }
}
