using Microsoft.EntityFrameworkCore;
using ExamenKookatelier.Data;
using ExamenKookatelier.Models;

namespace ExamenKookatelier.Repositories;

public class DeelnemerRepository : IDeelnemerRepository
{
    private readonly KookatelierContext _context;

    public DeelnemerRepository(KookatelierContext context)
    {
        _context = context;
    }

    public async Task<List<Deelnemer>> GetAllAsync()
    {
        return await _context.Deelnemers
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Deelnemer?> GetByIdAsync(int id)
    {
        return await _context.Deelnemers.FindAsync(id);
    }

    public async Task<Deelnemer> CreateAsync(Deelnemer deelnemer)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        deelnemer.Id = 0;

        _context.Deelnemers.Add(deelnemer);
        await _context.SaveChangesAsync();

        return deelnemer;
    }

    public async Task UpdateAsync(int id, Deelnemer deelnemer)
    {
        Deelnemer? bestaand = await _context.Deelnemers.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = deelnemer.Naam;
        bestaand.Voornaam = deelnemer.Voornaam;
        bestaand.Email = deelnemer.Email;
        bestaand.Inschrijfdatum = deelnemer.Inschrijfdatum;
        bestaand.Inschrijfgeld = deelnemer.Inschrijfgeld;
        bestaand.WorkshopId = deelnemer.WorkshopId;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Deelnemer? bestaand = await _context.Deelnemers.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Deelnemers.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Deelnemer>> GetByNaamAsync(string naam)
    {
        return await _context.Deelnemers
            .Where(x => x.Naam.ToLower() == naam.ToLower())
            .OrderBy(x => x.Id)
            .ToListAsync();
    }
}
