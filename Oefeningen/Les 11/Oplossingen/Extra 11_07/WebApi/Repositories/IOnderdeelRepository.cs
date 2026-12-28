using WebApi.Models;

namespace WebApi.Repositories;

public interface IOnderdeelRepository : IGenericRepository<Onderdeel>
{
    Task<bool> WordtGebruiktAsync(int onderdeelId);
}
