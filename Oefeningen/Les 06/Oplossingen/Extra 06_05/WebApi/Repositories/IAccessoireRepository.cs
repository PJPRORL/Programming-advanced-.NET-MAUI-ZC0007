using WebApi.Models;

namespace WebApi.Repositories;

public interface IAccessoireRepository
{
    Task<List<Accessoire>> GetAllAsync();
    Task<Accessoire?> GetByIdAsync(int id);
}
