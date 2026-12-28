using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class HerstellingRepository : IHerstellingRepository
{
    private readonly HerstelplaatsContext _context;

    public HerstellingRepository(HerstelplaatsContext context)
    {
        _context = context;
    }

    public async Task<List<Herstelling>> GetAllAsync()
    {
        return await _context.Herstellingen
            .OrderBy(x => x.KlantNaam)
            .ToListAsync();
    }

    public async Task<Herstelling?> GetByIdAsync(int id)
    {
        return await _context.Herstellingen.FindAsync(id);
    }

    public async Task<Herstelling> CreateAsync(Herstelling herstelling)
    {
        // het hoogste Id + 1, of 1 in een lege tabel
        herstelling.Id = (await _context.Herstellingen.MaxAsync(x => (int?)x.Id) ?? 0) + 1;

        _context.Herstellingen.Add(herstelling);
        await _context.SaveChangesAsync();

        return herstelling;
    }

    public async Task UpdateAsync(int id, Herstelling herstelling)
    {
        Herstelling? bestaand = await _context.Herstellingen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.KlantNaam = herstelling.KlantNaam;
        bestaand.Toestel = herstelling.Toestel;
        bestaand.Probleem = herstelling.Probleem;
        bestaand.Status = herstelling.Status;
        bestaand.Kostprijs = herstelling.Kostprijs;
        bestaand.TechniekerId = herstelling.TechniekerId;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Herstelling? bestaand = await _context.Herstellingen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Herstellingen.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Herstelling>> GetByStatusAsync(string status)
    {
        return await _context.Herstellingen
            .Where(x => x.Status.ToLower() == status.ToLower())
            .OrderBy(x => x.Kostprijs)
            .ToListAsync();
    }

    public async Task<List<Herstelling>> GetSortedByKostprijsAsync(bool descending)
    {
        IQueryable<Herstelling> query = _context.Herstellingen;

        // ThenBy: bij een gelijke waarde komt het kleinste Id eerst
        query = descending
            ? query.OrderByDescending(x => x.Kostprijs).ThenBy(x => x.Id)
            : query.OrderBy(x => x.Kostprijs).ThenBy(x => x.Id);

        return await query.ToListAsync();
    }

    public async Task<List<Herstelling>> GetDuurderDanAsync(double bedrag)
    {
        return await _context.Herstellingen
            .Where(x => x.Kostprijs > bedrag)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<List<string>> GetToestellenAsync()
    {
        return await _context.Herstellingen
            .Select(x => x.Toestel)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
    }

    public async Task<double> GetOmzetAsync()
    {
        // SumAsync geeft 0 bij een lege tabel: hier is geen controle nodig
        return await _context.Herstellingen.SumAsync(x => x.Kostprijs);
    }

    public async Task<double> GetGemiddeldeKostprijsAsync()
    {
        if (!await _context.Herstellingen.AnyAsync())
        {
            return 0;
        }

        return await _context.Herstellingen.AverageAsync(x => x.Kostprijs);
    }

    public async Task<double> GetGemiddeldeKostprijsByStatusAsync(string status)
    {
        if (!await HasAnyWithStatusAsync(status))
        {
            return 0;
        }

        return await _context.Herstellingen
            .Where(x => x.Status.ToLower() == status.ToLower())
            .AverageAsync(x => x.Kostprijs);
    }

    public async Task<double> GetLaagsteKostprijsAsync()
    {
        if (!await _context.Herstellingen.AnyAsync())
        {
            return 0;
        }

        return await _context.Herstellingen.MinAsync(x => x.Kostprijs);
    }

    public async Task<double> GetHoogsteKostprijsAsync()
    {
        if (!await _context.Herstellingen.AnyAsync())
        {
            return 0;
        }

        return await _context.Herstellingen.MaxAsync(x => x.Kostprijs);
    }

    public async Task<int> CountByStatusAsync(string status)
    {
        return await _context.Herstellingen
            .CountAsync(x => x.Status.ToLower() == status.ToLower());
    }

    public async Task<bool> HasAnyWithStatusAsync(string status)
    {
        return await _context.Herstellingen
            .AnyAsync(x => x.Status.ToLower() == status.ToLower());
    }

    public async Task<List<Herstelling>> GetByTechniekerIdAsync(int techniekerId)
    {
        return await _context.Herstellingen
            .Where(x => x.TechniekerId == techniekerId)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<List<HerstelOnderdeel>> GetHerstelOnderdelenAsync(int herstellingId)
    {
        return await _context.HerstelOnderdelen
            .Where(x => x.HerstellingId == herstellingId)
            .OrderBy(x => x.OnderdeelId)
            .ToListAsync();
    }

    public async Task<double> GetTotaalPrijsAsync(int herstellingId)
    {
        // prijs is een decimal en aantal een double: C# vraagt dat je zelf kiest
        return await _context.HerstelOnderdelen
            .Where(x => x.HerstellingId == herstellingId)
            .SumAsync(x => (double)x.Onderdeel!.Prijs * x.Aantal);
    }

    public async Task<bool> TechniekerBestaatAsync(int techniekerId)
    {
        return await _context.Techniekers.AnyAsync(x => x.Id == techniekerId);
    }

    public async Task<bool> HeeftOnderdelenAsync(int herstellingId)
    {
        return await _context.HerstelOnderdelen.AnyAsync(x => x.HerstellingId == herstellingId);
    }
}
