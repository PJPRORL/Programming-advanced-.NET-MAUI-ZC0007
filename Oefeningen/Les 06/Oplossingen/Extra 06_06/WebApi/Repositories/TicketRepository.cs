using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly ConcertzaalContext _context;

    public TicketRepository(ConcertzaalContext context)
    {
        _context = context;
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

    public async Task<List<Ticket>> GetAllesAsync()
    {
        return await _context.Tickets
            .OrderBy(t => t.Id)
            .ToListAsync();
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets.FindAsync(id);
    }

    public async Task<Ticket> CreateAsync(Ticket ticket)
    {
        ticket.Id = (await _context.Tickets.MaxAsync(t => (int?)t.Id) ?? 0) + 1;
        ticket.IsGeannuleerd = false;

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return ticket;
    }

    public async Task UpdateAsync(int id, Ticket ticket)
    {
        Ticket? bestaand = await _context.Tickets.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.Naam = ticket.Naam;
        bestaand.Rij = ticket.Rij;
        bestaand.Stoel = ticket.Stoel;
        bestaand.Prijs = ticket.Prijs;

        await _context.SaveChangesAsync();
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
        await _context.SaveChangesAsync();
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
        await _context.SaveChangesAsync();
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
}
