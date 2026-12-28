using WebApi.Models;

namespace WebApi.Repositories;

public interface IVerblijfRepository : IGenericRepository<Verblijf>
{
    Task<Verblijf?> GetVerblijfMetDierenAsync(int id);
    Task<List<Verblijf>> GetVerblijvenMetDierenAsync();
}
