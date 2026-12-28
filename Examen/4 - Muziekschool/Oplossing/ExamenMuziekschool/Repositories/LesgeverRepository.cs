using Microsoft.EntityFrameworkCore;
using ExamenMuziekschool.Data;
using ExamenMuziekschool.Models;

namespace ExamenMuziekschool.Repositories;

public class LesgeverRepository : ILesgeverRepository
{
    private readonly MuziekschoolContext _context;

    public LesgeverRepository(MuziekschoolContext context)
    {
        _context = context;
    }

    public async Task<List<Lesgever>> GetAllAsync()
    {
        return await _context.Lesgevers
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Lesgever?> GetByIdAsync(int id)
    {
        return await _context.Lesgevers.FindAsync(id);
    }

    public async Task<Lesgever> CreateAsync(Lesgever lesgever)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        lesgever.Id = 0;

        _context.Lesgevers.Add(lesgever);
        await _context.SaveChangesAsync();

        return lesgever;
    }

    public async Task UpdateAsync(int id, Lesgever lesgever)
    {
        Lesgever? bestaand = await _context.Lesgevers.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = lesgever.Naam;
        bestaand.Voornaam = lesgever.Voornaam;
        bestaand.Email = lesgever.Email;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Lesgever? bestaand = await _context.Lesgevers.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Lesgevers.Remove(bestaand);
        await _context.SaveChangesAsync();
    }
}
