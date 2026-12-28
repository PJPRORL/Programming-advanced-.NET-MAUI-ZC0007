using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class BestellijnRepository : IBestellijnRepository
{
    private readonly BestellijnContext _context;

    public BestellijnRepository(BestellijnContext context)
    {
        _context = context;
    }

    public async Task<List<Bestellijn>> GetActieveAsync()
    {
        return await _context.Bestellijnen
            .Where(b => b.IsActief)
            .OrderBy(b => b.Id)
            .ToListAsync();
    }

    public async Task<List<Bestellijn>> GetAllesAsync()
    {
        return await _context.Bestellijnen
            .OrderBy(b => b.Id)
            .ToListAsync();
    }

    public async Task<Bestellijn?> GetByIdAsync(int id)
    {
        return await _context.Bestellijnen.FindAsync(id);
    }

    public async Task<Bestellijn> CreateAsync(Bestellijn bestellijn)
    {
        bestellijn.Id = 0;
        bestellijn.IsActief = true;

        _context.Bestellijnen.Add(bestellijn);
        await _context.SaveChangesAsync();

        return bestellijn;
    }

    public async Task UpdateAsync(int id, Bestellijn bestellijn)
    {
        Bestellijn? bestaand = await _context.Bestellijnen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.Omschrijving = bestellijn.Omschrijving;
        bestaand.Aantal = bestellijn.Aantal;
        bestaand.StukPrijs = bestellijn.StukPrijs;

        await _context.SaveChangesAsync();
    }

    public async Task SchrapAsync(int id)
    {
        await ZetActiefAsync(id, false);
    }

    public async Task HerstelAsync(int id)
    {
        await ZetActiefAsync(id, true);
    }

    private async Task ZetActiefAsync(int id, bool isActief)
    {
        Bestellijn? bestaand = await _context.Bestellijnen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.IsActief = isActief;
        await _context.SaveChangesAsync();
    }

    public async Task SchrapAllesAsync()
    {
        List<Bestellijn> actief = await GetActieveAsync();

        foreach (Bestellijn lijn in actief)
        {
            lijn.IsActief = false;
        }

        await _context.SaveChangesAsync();
    }

    public async Task<double> GetTotaalActiefAsync()
    {
        return await TotaalAsync(true);
    }

    public async Task<BestelFiche> GetFicheAsync()
    {
        int actief = await _context.Bestellijnen.CountAsync(b => b.IsActief);

        return new BestelFiche
        {
            AantalActieveLijnen = actief,
            AantalGeschrapteLijnen = await _context.Bestellijnen.CountAsync(b => !b.IsActief),
            TotaalActief = await TotaalAsync(true),
            TotaalGeschrapt = await TotaalAsync(false),
            DuursteActieveLijn = await _context.Bestellijnen
                .Where(b => b.IsActief)
                .OrderByDescending(b => b.Aantal * b.StukPrijs)
                .FirstOrDefaultAsync(),
            IsLeeg = actief == 0
        };
    }

    // de som van aantal x stukprijs, afgerond op twee cijfers
    private async Task<double> TotaalAsync(bool actief)
    {
        double som = await _context.Bestellijnen
            .Where(b => b.IsActief == actief)
            .SumAsync(b => b.Aantal * b.StukPrijs);

        return Math.Round(som, 2);
    }

    public async Task<List<Bestellijn>> GetBovenAsync(double bedrag)
    {
        return await _context.Bestellijnen
            .Where(b => b.IsActief && b.Aantal * b.StukPrijs > bedrag)
            .OrderBy(b => b.Id)
            .ToListAsync();
    }

    public async Task<double> GetGemiddeldeLijnwaardeAsync()
    {
        if (!await HasAnyActiefAsync())
        {
            return 0;
        }

        return await _context.Bestellijnen
            .Where(b => b.IsActief)
            .AverageAsync(b => b.Aantal * b.StukPrijs);
    }

    public async Task<bool> HasAnyActiefAsync()
    {
        return await _context.Bestellijnen.AnyAsync(b => b.IsActief);
    }

    public async Task SchrapAllesVanBestellingAsync(int bestellingId)
    {
        List<Bestellijn> actief = await _context.Bestellijnen
            .Where(b => b.BestellingId == bestellingId && b.IsActief)
            .ToListAsync();

        foreach (Bestellijn lijn in actief)
        {
            lijn.IsActief = false;
        }

        await _context.SaveChangesAsync();
    }

    public async Task<bool> HasAnyActiefInBestellingAsync(int bestellingId)
    {
        return await _context.Bestellijnen
            .AnyAsync(b => b.BestellingId == bestellingId && b.IsActief);
    }

    public async Task<int> CountActiefByKlantAsync(string klantnaam)
    {
        // via Bestelling naar de klantnaam: EF Core maakt er een join van
        return await _context.Bestellijnen
            .CountAsync(b => b.IsActief && b.Bestelling!.Klantnaam.ToLower() == klantnaam.ToLower());
    }
}
