using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class BestellingRepository : IBestellingRepository
{
    private readonly WebshopContext _context;

    public BestellingRepository(WebshopContext context)
    {
        _context = context;
    }

    public async Task<Bestelling> CreateAsync(Bestelling bestelling)
    {
        bestelling.Id = (await _context.Bestellingen.MaxAsync(b => (int?)b.Id) ?? 0) + 1;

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

        // Restrict: eerst de lijnen weg, dan pas de bestelling
        List<OrderLijn> lijnen = await GetOrderLijnenAsync(id);

        _context.OrderLijnen.RemoveRange(lijnen);
        _context.Bestellingen.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Bestelling>> GetAllAsync()
    {
        return await _context.Bestellingen
            .OrderBy(b => b.KlantId)
            .ToListAsync();
    }

    public async Task<Bestelling?> GetByIdAsync(int id)
    {
        return await _context.Bestellingen.FindAsync(id);
    }

    public async Task UpdateAsync(int id, Bestelling bestelling)
    {
        Bestelling? bestaand = await _context.Bestellingen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.KlantId = bestelling.KlantId;
        await _context.SaveChangesAsync();
    }

    public async Task<List<Bestelling>> GetByKlantIdAsync(int klantId)
    {
        return await _context.Bestellingen
            .Where(b => b.KlantId == klantId)
            .OrderBy(b => b.Id)
            .ToListAsync();
    }

    public async Task<List<OrderLijn>> GetOrderLijnenAsync(int bestellingId)
    {
        return await _context.OrderLijnen
            .Where(o => o.BestellingId == bestellingId)
            .OrderBy(o => o.ProductId)
            .ToListAsync();
    }

    public async Task<double> GetTotaalPrijsAsync(int bestellingId)
    {
        // Prijs is een decimal, Aantal een double: reken alles in double
        return await _context.OrderLijnen
            .Where(o => o.BestellingId == bestellingId)
            .SumAsync(o => (double)o.Product!.Prijs * o.Aantal);
    }
}
