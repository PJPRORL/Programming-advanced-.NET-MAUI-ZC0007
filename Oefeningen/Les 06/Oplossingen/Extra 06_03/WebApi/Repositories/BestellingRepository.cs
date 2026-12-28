using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class BestellingRepository : IBestellingRepository
{
    private readonly BestellijnContext _context;

    public BestellingRepository(BestellijnContext context)
    {
        _context = context;
    }

    public async Task<List<Bestelling>> GetAllAsync()
    {
        return await _context.Bestellingen
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Bestelling?> GetByIdAsync(int id)
    {
        return await _context.Bestellingen.FindAsync(id);
    }

    public async Task<Bestelling> CreateAsync(Bestelling bestelling)
    {
        bestelling.Id = 0;

        _context.Bestellingen.Add(bestelling);
        await _context.SaveChangesAsync();

        return bestelling;
    }

    public async Task DeleteAsync(int id)
    {
        Bestelling? bestaand = await _context.Bestellingen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Bestellingen.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HeeftLijnenAsync(int bestellingId)
    {
        return await _context.Bestellijnen.AnyAsync(x => x.BestellingId == bestellingId);
    }

    public async Task<BestelFiche> GetFicheAsync(int bestellingId)
    {
        // een query die nog niet verstuurd is: hieronder bouwen we er vijf op
        IQueryable<Bestellijn> lijnen = _context.Bestellijnen
            .AsNoTracking()
            .Where(x => x.BestellingId == bestellingId);

        int actief = await lijnen.CountAsync(x => x.IsActief);
        double totaalActief = await lijnen.Where(x => x.IsActief).SumAsync(x => x.Aantal * x.StukPrijs);
        double totaalGeschrapt = await lijnen.Where(x => !x.IsActief).SumAsync(x => x.Aantal * x.StukPrijs);

        return new BestelFiche
        {
            AantalActieveLijnen = actief,
            AantalGeschrapteLijnen = await lijnen.CountAsync(x => !x.IsActief),
            TotaalActief = Math.Round(totaalActief, 2),
            TotaalGeschrapt = Math.Round(totaalGeschrapt, 2),
            DuursteActieveLijn = await lijnen
                .Where(x => x.IsActief)
                .OrderByDescending(x => x.Aantal * x.StukPrijs)
                .FirstOrDefaultAsync(),
            IsLeeg = actief == 0
        };
    }
}
