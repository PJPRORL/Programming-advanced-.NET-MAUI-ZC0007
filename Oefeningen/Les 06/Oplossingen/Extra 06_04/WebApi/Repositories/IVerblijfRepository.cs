using WebApi.Models;

namespace WebApi.Repositories;

public interface IVerblijfRepository
{
    Task<List<Verblijf>> GetAllAsync();
    Task<Verblijf?> GetByIdAsync(int id);
    Task<Verblijf> CreateAsync(Verblijf verblijf);
    Task DeleteAsync(int id);
    Task<List<Dier>> GetDierenAsync(int verblijfId);
    Task<int> CountDierenAsync(int verblijfId);
    Task<bool> HeeftDierenAsync(int verblijfId);
}
