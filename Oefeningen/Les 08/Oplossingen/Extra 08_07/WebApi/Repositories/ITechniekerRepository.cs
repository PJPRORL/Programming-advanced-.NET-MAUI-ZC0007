using WebApi.Models;

namespace WebApi.Repositories;

public interface ITechniekerRepository : IGenericRepository<Technieker>
{
    Task<Technieker?> GetTechniekerMetHerstellingenAsync(int techniekerId);
}
