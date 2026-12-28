using WebApi.Models;

namespace WebApi.Repositories;

public interface IBehuizingRepository
{
    Task<List<Behuizing>> GetAllAsync();
    Task<Behuizing?> GetByIdAsync(int id);
    Task<List<Compatibiliteit>> GetCompatibiliteitenAsync(int behuizingId);
    Task<double> GetVolPrijsAsync(int behuizingId);
}
