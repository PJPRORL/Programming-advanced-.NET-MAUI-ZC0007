using ExamenHardwareBeurs.Models;

namespace ExamenHardwareBeurs.Repositories;

public interface ISprekerRepository
{
    Task<List<Spreker>> GetAllAsync();
    Task<Spreker?> GetByIdAsync(int id);
    Task<Spreker> CreateAsync(Spreker spreker);
    Task UpdateAsync(int id, Spreker spreker);
    Task DeleteAsync(int id);
}
