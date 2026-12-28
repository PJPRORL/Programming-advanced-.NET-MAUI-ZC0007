using ExamenKookatelier.Models;

namespace ExamenKookatelier.Repositories;

public interface IChefRepository
{
    Task<List<Chef>> GetAllAsync();
    Task<Chef?> GetByIdAsync(int id);
    Task<Chef> CreateAsync(Chef chef);
    Task UpdateAsync(int id, Chef chef);
    Task DeleteAsync(int id);
}
