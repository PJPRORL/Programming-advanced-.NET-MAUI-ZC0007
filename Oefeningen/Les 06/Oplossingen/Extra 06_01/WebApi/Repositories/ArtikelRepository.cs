using Microsoft.EntityFrameworkCore;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Repositories;

public class ArtikelRepository : IArtikelRepository
{
    private readonly ArtikelContext _context;

    public ArtikelRepository(ArtikelContext context)
    {
        _context = context;
    }

    public async Task<List<Artikel>> GetAllAsync()
    {
        return await _context.Artikelen
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<Artikel?> GetByIdAsync(int id)
    {
        return await _context.Artikelen.FindAsync(id);
    }

    public async Task<List<Artikel>> GetBySoortAsync(string soort)
    {
        return await _context.Artikelen
            .Where(a => a.Soort.ToLower() == soort.ToLower())
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<List<Artikel>> GetVoorradigAsync()
    {
        return await _context.Artikelen
            .Where(a => a.AantalOpVoorraad > 0)
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<List<Artikel>> GetByMerkAsync(string merk)
    {
        return await _context.Artikelen
            .Where(a => a.Merk.ToLower() == merk.ToLower())
            .OrderBy(a => a.Id)
            .ToListAsync();
    }

    public async Task<List<string>> GetMerkenAsync()
    {
        return await _context.Artikelen
            .Select(a => a.Merk)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync();
    }

    public async Task<List<Artikel>> GetSortedByPrijsAsync(bool descending)
    {
        if (descending)
        {
            return await _context.Artikelen
                .OrderByDescending(a => a.Prijs)
                .ToListAsync();
        }

        return await _context.Artikelen
            .OrderBy(a => a.Prijs)
            .ToListAsync();
    }

    public async Task<int> CountBySoortAsync(string soort)
    {
        return await _context.Artikelen
            .CountAsync(a => a.Soort.ToLower() == soort.ToLower());
    }

    public async Task<bool> HasAnyVanMerkAsync(string merk)
    {
        return await _context.Artikelen
            .AnyAsync(a => a.Merk.ToLower() == merk.ToLower());
    }
}
