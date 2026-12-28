using WebApi.Models;

namespace WebApi.Repositories;

public interface IBehuizingRepository : IGenericRepository<Behuizing>
{
    Task<List<Compatibiliteit>> GetCompatibiliteitenAsync(int behuizingId);
    Task<double> GetVolPrijsAsync(int behuizingId);
    Task<Behuizing?> GetBehuizingMetVentilatorenAsync(int id);
}
