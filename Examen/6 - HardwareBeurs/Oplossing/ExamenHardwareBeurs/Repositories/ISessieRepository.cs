using ExamenHardwareBeurs.Models;

namespace ExamenHardwareBeurs.Repositories;

public interface ISessieRepository
{
    Task<List<Sessie>> GetAllAsync();
    Task<Sessie?> GetByIdAsync(int id);
    Task<Sessie> CreateAsync(Sessie sessie);
    Task UpdateAsync(int id, Sessie sessie);
    Task DeleteAsync(int id);
    Task<bool> HeeftBezoekersAsync(int id);
}
