using ExamenHardwareBeurs.Models;

namespace ExamenHardwareBeurs.Repositories;

public interface IBezoekerRepository
{
    Task<List<Bezoeker>> GetAllAsync();
    Task<Bezoeker?> GetByIdAsync(int id);
    Task<Bezoeker> CreateAsync(Bezoeker bezoeker);
    Task UpdateAsync(int id, Bezoeker bezoeker);
    Task DeleteAsync(int id);
    Task<List<Bezoeker>> GetByNaamAsync(string naam);
}
