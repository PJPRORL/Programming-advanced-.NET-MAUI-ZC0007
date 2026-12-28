using ExamenNovember.Models;

namespace ExamenNovember.Repositories;

public interface IDocentRepository
{
    Task<List<Docent>> GetAllAsync();
    Task<Docent?> GetByIdAsync(int id);
    Task<Docent> CreateAsync(Docent docent);
    Task UpdateAsync(int id, Docent docent);
    Task DeleteAsync(int id);
}
