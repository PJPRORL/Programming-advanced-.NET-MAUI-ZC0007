using ExamenRijschool.Models;

namespace ExamenRijschool.Repositories;

public interface IVoertuigRepository : IGenericRepository<Voertuig>
{
    Task<bool> WordtGebruiktAsync(int id);
}
