using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class ConcertRepository : IConcertRepository
{
    private readonly KlankkastContext _context;

    public ConcertRepository(KlankkastContext context)
    {
        _context = context;
    }

    public async Task<List<Concert>> GetAllAsync()
    {
        return await _context.Concerten
            .OrderBy(x => x.Datum)
            .ToListAsync();
    }

    public async Task<Concert?> GetByIdAsync(int id)
    {
        return await _context.Concerten.FindAsync(id);
    }

    public async Task<Concert> CreateAsync(Concert concert)
    {
        // het Id uit de body telt niet: het hoogste plus één, of 1 in een lege tabel
        concert.Id = (await _context.Concerten.MaxAsync(x => (int?)x.Id) ?? 0) + 1;

        _context.Concerten.Add(concert);
        await _context.SaveChangesAsync();

        return concert;
    }

    public async Task UpdateAsync(int id, Concert concert)
    {
        Concert? bestaand = await _context.Concerten.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Titel = concert.Titel;
        bestaand.Artiest = concert.Artiest;
        bestaand.Datum = concert.Datum;
        bestaand.TicketPrijs = concert.TicketPrijs;
        bestaand.ZaalId = concert.ZaalId;

        await _context.SaveChangesAsync();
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

    public async Task<List<Concert>> GetByZaalIdAsync(int zaalId)
    {
        return await _context.Concerten
            .Where(c => c.ZaalId == zaalId)
            .OrderBy(c => c.Datum)
            .ToListAsync();
    }

    public async Task<List<Concert>> GetInPeriodeAsync(DateTime van, DateTime tot)
    {
        // een datum uit de URL heeft geen tijdzone: zeg dat het UTC is, anders weigert PostgreSQL
        DateTime begin = DateTime.SpecifyKind(van.Date, DateTimeKind.Utc);

        // tot en met: alles vóór middernacht van de dag erna
        DateTime einde = DateTime.SpecifyKind(tot.Date.AddDays(1), DateTimeKind.Utc);

        return await _context.Concerten
            .Where(c => c.Datum >= begin && c.Datum < einde)
            .OrderBy(c => c.Datum)
            .ToListAsync();
    }

    public async Task<List<Ticket>> GetTicketsAsync(int concertId)
    {
        return await _context.Tickets
            .Where(t => t.ConcertId == concertId)
            .OrderBy(t => t.BezoekerId)
            .ToListAsync();
    }

    public async Task<double> GetOmzetAsync(int concertId)
    {
        // via de navigation property naar de prijs: EF Core maakt er een join van
        return await _context.Tickets
            .Where(t => t.ConcertId == concertId)
            .SumAsync(t => (double)t.Concert!.TicketPrijs * t.Aantal * (1 - t.Korting));
    }

    public async Task<int> GetAantalVerkochtAsync(int concertId)
    {
        return await _context.Tickets
            .Where(t => t.ConcertId == concertId)
            .SumAsync(t => t.Aantal);
    }

    public async Task<int?> GetVrijePlaatsenAsync(int concertId)
    {
        // (int?): bestaat het concert niet, dan is het antwoord null, en niet 0
        int? capaciteit = await _context.Concerten
            .Where(c => c.Id == concertId)
            .Select(c => (int?)c.Zaal!.Capaciteit)
            .FirstOrDefaultAsync();

        if (capaciteit == null)
        {
            return null;
        }

        return capaciteit - await GetAantalVerkochtAsync(concertId);
    }

    public async Task<bool> ZaalBestaatAsync(int zaalId)
    {
        return await _context.Zalen.AnyAsync(z => z.Id == zaalId);
    }
}
