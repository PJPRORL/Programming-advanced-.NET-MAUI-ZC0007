using ExamenRijschool.Models;

namespace ExamenRijschool.Repositories;

public interface ILeerlingRepository : IGenericRepository<Leerling>
{
    Task<List<Leerling>> GetAlleMetInstructeurAsync();
    Task<Leerling?> GetMetInstructeurAsync(int id);
    Task<List<Leerling>> GetByNaamAsync(string naam);
}
