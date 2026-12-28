using Microsoft.EntityFrameworkCore;
using ExamenHardwareBeurs.Data;
using ExamenHardwareBeurs.Models;

namespace ExamenHardwareBeurs.Repositories;

public class SessieRepository : ISessieRepository
{
    private readonly HardwareBeursContext _context;

    public SessieRepository(HardwareBeursContext context)
    {
        _context = context;
    }

    public async Task<List<Sessie>> GetAllAsync()
    {
        return await _context.Sessies
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Sessie?> GetByIdAsync(int id)
    {
        return await _context.Sessies.FindAsync(id);
    }

    public async Task<Sessie> CreateAsync(Sessie sessie)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        sessie.Id = 0;

        _context.Sessies.Add(sessie);
        await _context.SaveChangesAsync();

        return sessie;
    }

    public async Task UpdateAsync(int id, Sessie sessie)
    {
        Sessie? bestaand = await _context.Sessies.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = sessie.Naam;
        bestaand.Zaal = sessie.Zaal;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Sessie? bestaand = await _context.Sessies.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Sessies.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HeeftBezoekersAsync(int id)
    {
        return await _context.Bezoekers.AnyAsync(x => x.SessieId == id);
    }
}
