using ExamenRijschool.Models;

namespace ExamenRijschool.Repositories;

public interface IInstructeurRepository : IGenericRepository<Instructeur>
{
    Task<Instructeur?> GetMetDetailsAsync(int id);
    Task<int> CountLeerlingenAsync(int id);
}
