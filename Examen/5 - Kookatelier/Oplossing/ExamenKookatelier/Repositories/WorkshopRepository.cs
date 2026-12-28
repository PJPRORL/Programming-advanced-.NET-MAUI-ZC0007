using Microsoft.EntityFrameworkCore;
using ExamenKookatelier.Data;
using ExamenKookatelier.Models;

namespace ExamenKookatelier.Repositories;

public class WorkshopRepository : IWorkshopRepository
{
    private readonly KookatelierContext _context;

    public WorkshopRepository(KookatelierContext context)
    {
        _context = context;
    }

    public async Task<List<Workshop>> GetAllAsync()
    {
        return await _context.Workshops
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Workshop?> GetByIdAsync(int id)
    {
        return await _context.Workshops.FindAsync(id);
    }

    public async Task<Workshop> CreateAsync(Workshop workshop)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        workshop.Id = 0;

        _context.Workshops.Add(workshop);
        await _context.SaveChangesAsync();

        return workshop;
    }

    public async Task UpdateAsync(int id, Workshop workshop)
    {
        Workshop? bestaand = await _context.Workshops.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = workshop.Naam;
        bestaand.Lokaal = workshop.Lokaal;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Workshop? bestaand = await _context.Workshops.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Workshops.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HeeftDeelnemersAsync(int id)
    {
        return await _context.Deelnemers.AnyAsync(x => x.WorkshopId == id);
    }
}
