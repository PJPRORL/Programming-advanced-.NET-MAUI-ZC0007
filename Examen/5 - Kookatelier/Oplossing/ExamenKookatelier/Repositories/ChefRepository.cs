using Microsoft.EntityFrameworkCore;
using ExamenKookatelier.Data;
using ExamenKookatelier.Models;

namespace ExamenKookatelier.Repositories;

public class ChefRepository : IChefRepository
{
    private readonly KookatelierContext _context;

    public ChefRepository(KookatelierContext context)
    {
        _context = context;
    }

    public async Task<List<Chef>> GetAllAsync()
    {
        return await _context.Chefs
            .OrderBy(x => x.Id)
            .ToListAsync();
    }

    public async Task<Chef?> GetByIdAsync(int id)
    {
        return await _context.Chefs.FindAsync(id);
    }

    public async Task<Chef> CreateAsync(Chef chef)
    {
        // 0: de database kiest het Id, wat de client ook meestuurt
        chef.Id = 0;

        _context.Chefs.Add(chef);
        await _context.SaveChangesAsync();

        return chef;
    }

    public async Task UpdateAsync(int id, Chef chef)
    {
        Chef? bestaand = await _context.Chefs.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        // elk veld van de opgave, en de vreemde sleutel
        bestaand.Naam = chef.Naam;
        bestaand.Voornaam = chef.Voornaam;
        bestaand.Email = chef.Email;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        Chef? bestaand = await _context.Chefs.FindAsync(id);

        if (bestaand == null)
        {
            return;
        }

        _context.Chefs.Remove(bestaand);
        await _context.SaveChangesAsync();
    }
}
