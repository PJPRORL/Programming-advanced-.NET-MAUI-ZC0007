using ExamenKookatelier.Models;

namespace ExamenKookatelier.Repositories;

public interface IWorkshopRepository
{
    Task<List<Workshop>> GetAllAsync();
    Task<Workshop?> GetByIdAsync(int id);
    Task<Workshop> CreateAsync(Workshop workshop);
    Task UpdateAsync(int id, Workshop workshop);
    Task DeleteAsync(int id);
    Task<bool> HeeftDeelnemersAsync(int id);
}
