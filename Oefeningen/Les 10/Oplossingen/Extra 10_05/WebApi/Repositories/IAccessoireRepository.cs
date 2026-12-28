using WebApi.Models;

namespace WebApi.Repositories;

public interface IAccessoireRepository : IGenericRepository<Accessoire>
{
    Task<Accessoire?> GetAccessoireMetFietsenAsync(int id);
}
