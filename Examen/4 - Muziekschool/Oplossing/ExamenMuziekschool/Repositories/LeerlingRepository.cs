using Microsoft.EntityFrameworkCore;
using ExamenMuziekschool.Data;
using ExamenMuziekschool.Models;

namespace ExamenMuziekschool.Repositories;

public class LeerlingRepository : ILeerlingRepository
{
    private readonly MuziekschoolContext _context;

    public LeerlingRepository(MuziekschoolContext context)
    {
        _context = context;
    }

    public async Task<List<Leerling>> GetAllAsync()
    {
        return await _context.Leerlingen
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Leerling?> GetByIdAsync(int id)
    {
        return await _context.Leerlingen.FindAsync(id);
    }

    public async Task<Leerling> CreateAsync(Leerling leerling)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        leerling.Id = 0;

        _context.Leerlingen.Add(leerling);
        await _context.SaveChangesAsync();

        return leerling;
    }

    public async Task UpdateAsync(int id, Leerling leerling)
    {
        Leerling? bestaand = await _context.Leerlingen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = leerling.Naam;
        bestaand.Voornaam = leerling.Voornaam;
        bestaand.Email = leerling.Email;
        bestaand.Inschrijfdatum = leerling.Inschrijfdatum;
        bestaand.InstrumentId = leerling.InstrumentId;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Leerling? bestaand = await _context.Leerlingen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Leerlingen.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Leerling>> GetByNaamAsync(string naam)
    {
        return await _context.Leerlingen
            .Where(x => x.Naam.ToLower() == naam.ToLower())
            .OrderBy(x => x.Id)
            .ToListAsync();
    }
}
