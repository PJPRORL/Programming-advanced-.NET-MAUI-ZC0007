using Microsoft.EntityFrameworkCore;
using ExamenNovember.Data;
using ExamenNovember.Models;

namespace ExamenNovember.Repositories;

public class KlasRepository : IKlasRepository
{
    private readonly SchoolContext _context;

    public KlasRepository(SchoolContext context)
    {
        _context = context;
    }

    public async Task<List<Klas>> GetAllAsync()
    {
        return await _context.Klassen
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Klas?> GetByIdAsync(int id)
    {
        return await _context.Klassen.FindAsync(id);
    }

    public async Task<Klas> CreateAsync(Klas klas)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        klas.Id = 0;

        _context.Klassen.Add(klas);
        await _context.SaveChangesAsync();

        return klas;
    }

    public async Task UpdateAsync(int id, Klas klas)
    {
        Klas? bestaand = await _context.Klassen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = klas.Naam;
        bestaand.Schooljaar = klas.Schooljaar;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Klas? bestaand = await _context.Klassen.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Klassen.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HeeftStudentenAsync(int id)
    {
        return await _context.Studenten.AnyAsync(x => x.KlasId == id);
    }
}
