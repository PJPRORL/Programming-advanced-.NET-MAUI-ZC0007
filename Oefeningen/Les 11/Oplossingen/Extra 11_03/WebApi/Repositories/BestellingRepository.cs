using Microsoft.EntityFrameworkCore;
using Mapster;
using WebApi.DTOs.Bestellijnen;
using WebApi.DTOs.Bestellingen;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class BestellingRepository : GenericRepository<Bestelling>, IBestellingRepository
{
    public BestellingRepository(BestellijnContext context) : base(context)
    {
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
            DuursteActieveLijn = (await lijnen
                .Where(x => x.IsActief)
                .OrderByDescending(x => x.Aantal * x.StukPrijs)
                .FirstOrDefaultAsync())?.Adapt<BestellijnDto>(),
            IsLeeg = actief == 0
        };
    }

    public async Task<Bestelling?> GetBestellingMetLijnenAsync(int id)
    {
        return await _context.Bestellingen
            .Include(x => x.Bestellijnen)
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<Bestelling>> GetBestellingenVanKlantAsync(string klantnaam)
    {
        return await _context.Bestellingen
            .Where(x => x.Klantnaam.ToLower() == klantnaam.ToLower())
            .Include(x => x.Bestellijnen)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<bool> ReferentieBestaatAsync(string referentie)
    {
        return await _context.Bestellingen.AnyAsync(x => x.Referentie == referentie);
    }

    public async Task<int> AantalBestellingenVanKlantAsync(string klantnaam)
    {
        return await _context.Bestellingen.CountAsync(x => x.Klantnaam.ToLower() == klantnaam.ToLower());
    }
}
