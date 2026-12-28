using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class LeverancierRepository : ILeverancierRepository
{
    private readonly ArtikelContext _context;

    public LeverancierRepository(ArtikelContext context)
    {
        _context = context;
    }

    public async Task<List<Leverancier>> GetAllAsync()
    {
        return await _context.Leveranciers
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Leverancier?> GetByIdAsync(int id)
    {
        return await _context.Leveranciers.FindAsync(id);
    }

    public async Task<Leverancier> CreateAsync(Leverancier leverancier)
    {
        leverancier.Id = 0;

        _context.Leveranciers.Add(leverancier);
        await _context.SaveChangesAsync();

        return leverancier;
    }

    public async Task DeleteAsync(int id)
    {
        Leverancier? bestaand = await _context.Leveranciers.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Leveranciers.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Artikel>> GetArtikelenAsync(int leverancierId)
    {
        return await _context.Artikelen
            .AsNoTracking()
            .Where(x => x.LeverancierId == leverancierId)
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<int> CountArtikelenAsync(int leverancierId)
    {
        return await _context.Artikelen.CountAsync(x => x.LeverancierId == leverancierId);
    }

    public async Task<bool> HeeftArtikelenAsync(int leverancierId)
    {
        return await _context.Artikelen.AnyAsync(x => x.LeverancierId == leverancierId);
    }
}
