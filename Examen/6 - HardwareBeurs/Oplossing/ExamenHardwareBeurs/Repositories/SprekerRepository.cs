using Microsoft.EntityFrameworkCore;
using ExamenHardwareBeurs.Data;
using ExamenHardwareBeurs.Models;

namespace ExamenHardwareBeurs.Repositories;

public class SprekerRepository : ISprekerRepository
{
    private readonly HardwareBeursContext _context;

    public SprekerRepository(HardwareBeursContext context)
    {
        _context = context;
    }

    public async Task<List<Spreker>> GetAllAsync()
    {
        return await _context.Sprekers
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Spreker?> GetByIdAsync(int id)
    {
        return await _context.Sprekers.FindAsync(id);
    }

    public async Task<Spreker> CreateAsync(Spreker spreker)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        spreker.Id = 0;

        _context.Sprekers.Add(spreker);
        await _context.SaveChangesAsync();

        return spreker;
    }

    public async Task UpdateAsync(int id, Spreker spreker)
    {
        Spreker? bestaand = await _context.Sprekers.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = spreker.Naam;
        bestaand.Voornaam = spreker.Voornaam;
        bestaand.Email = spreker.Email;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Spreker? bestaand = await _context.Sprekers.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Sprekers.Remove(bestaand);
        await _context.SaveChangesAsync();
    }
}
