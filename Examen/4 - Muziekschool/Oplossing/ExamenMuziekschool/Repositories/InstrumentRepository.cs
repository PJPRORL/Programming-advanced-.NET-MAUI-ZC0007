using Microsoft.EntityFrameworkCore;
using ExamenMuziekschool.Data;
using ExamenMuziekschool.Models;

namespace ExamenMuziekschool.Repositories;

public class InstrumentRepository : IInstrumentRepository
{
    private readonly MuziekschoolContext _context;

    public InstrumentRepository(MuziekschoolContext context)
    {
        _context = context;
    }

    public async Task<List<Instrument>> GetAllAsync()
    {
        return await _context.Instrumenten
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Instrument?> GetByIdAsync(int id)
    {
        return await _context.Instrumenten.FindAsync(id);
    }

    public async Task<Instrument> CreateAsync(Instrument instrument)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        instrument.Id = 0;

        _context.Instrumenten.Add(instrument);
        await _context.SaveChangesAsync();

        return instrument;
    }

    public async Task UpdateAsync(int id, Instrument instrument)
    {
        Instrument? bestaand = await _context.Instrumenten.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = instrument.Naam;
        bestaand.Categorie = instrument.Categorie;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Instrument? bestaand = await _context.Instrumenten.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Instrumenten.Remove(bestaand);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> HeeftLeerlingenAsync(int id)
    {
        return await _context.Leerlingen.AnyAsync(x => x.InstrumentId == id);
    }
}
