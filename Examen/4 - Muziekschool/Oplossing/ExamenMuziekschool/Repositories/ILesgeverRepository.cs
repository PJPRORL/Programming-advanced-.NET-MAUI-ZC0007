using ExamenMuziekschool.Models;

namespace ExamenMuziekschool.Repositories;

public interface ILesgeverRepository
{
    Task<List<Lesgever>> GetAllAsync();
    Task<Lesgever?> GetByIdAsync(int id);
    Task<Lesgever> CreateAsync(Lesgever lesgever);
    Task UpdateAsync(int id, Lesgever lesgever);
    Task DeleteAsync(int id);
}
