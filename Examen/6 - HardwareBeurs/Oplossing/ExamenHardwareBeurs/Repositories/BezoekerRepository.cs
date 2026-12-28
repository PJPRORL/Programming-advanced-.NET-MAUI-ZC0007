using Microsoft.EntityFrameworkCore;
using ExamenHardwareBeurs.Data;
using ExamenHardwareBeurs.Models;

namespace ExamenHardwareBeurs.Repositories;

public class BezoekerRepository : IBezoekerRepository
{
    private readonly HardwareBeursContext _context;

    public BezoekerRepository(HardwareBeursContext context)
    {
        _context = context;
    }

    public async Task<List<Bezoeker>> GetAllAsync()
    {
        return await _context.Bezoekers
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Bezoeker?> GetByIdAsync(int id)
    {
        return await _context.Bezoekers.FindAsync(id);
    }

    public async Task<Bezoeker> CreateAsync(Bezoeker bezoeker)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        bezoeker.Id = 0;

        _context.Bezoekers.Add(bezoeker);
        await _context.SaveChangesAsync();

        return bezoeker;
    }

    public async Task UpdateAsync(int id, Bezoeker bezoeker)
    {
        Bezoeker? bestaand = await _context.Bezoekers.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = bezoeker.Naam;
        bestaand.Voornaam = bezoeker.Voornaam;
        bestaand.Email = bezoeker.Email;
        bestaand.Registratiedatum = bezoeker.Registratiedatum;
        bestaand.SessieId = bezoeker.SessieId;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Bezoeker? bestaand = await _context.Bezoekers.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Bezoekers.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Bezoeker>> GetByNaamAsync(string naam)
    {
        return await _context.Bezoekers
            .Where(x => x.Naam.ToLower() == naam.ToLower())
            .OrderBy(x => x.Id)
            .ToListAsync();
    }
}
