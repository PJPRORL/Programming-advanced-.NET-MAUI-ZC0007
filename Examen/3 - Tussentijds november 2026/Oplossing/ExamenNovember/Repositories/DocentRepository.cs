using Microsoft.EntityFrameworkCore;
using ExamenNovember.Data;
using ExamenNovember.Models;

namespace ExamenNovember.Repositories;

public class DocentRepository : IDocentRepository
{
    private readonly SchoolContext _context;

    public DocentRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<List<Docent>> GetAllAsync()
    {
        return await _context.Docenten
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Docent?> GetByIdAsync(int id)
    {
        return await _context.Docenten.FindAsync(id);
    }

    public async Task<Docent> CreateAsync(Docent docent)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        docent.Id = 0;

        _context.Docenten.Add(docent);
        await _context.SaveChangesAsync();

        return docent;
    }

    public async Task UpdateAsync(int id, Docent docent)
    {
        Docent? bestaand = await _context.Docenten.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = docent.Naam;
        bestaand.Voornaam = docent.Voornaam;
        bestaand.Email = docent.Email;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Docent? bestaand = await _context.Docenten.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Docenten.Remove(bestaand);
        await _context.SaveChangesAsync();
    }
}
