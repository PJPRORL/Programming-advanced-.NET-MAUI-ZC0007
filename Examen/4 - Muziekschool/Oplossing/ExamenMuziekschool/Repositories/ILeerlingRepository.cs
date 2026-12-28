using ExamenMuziekschool.Models;

namespace ExamenMuziekschool.Repositories;

public interface ILeerlingRepository
{
    Task<List<Leerling>> GetAllAsync();
    Task<Leerling?> GetByIdAsync(int id);
    Task<Leerling> CreateAsync(Leerling leerling);
    Task UpdateAsync(int id, Leerling leerling);
    Task DeleteAsync(int id);
    Task<List<Leerling>> GetByNaamAsync(string naam);
}
