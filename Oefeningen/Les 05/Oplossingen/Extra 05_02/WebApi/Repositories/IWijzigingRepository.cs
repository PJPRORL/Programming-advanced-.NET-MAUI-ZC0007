using WebApi.Models;

namespace WebApi.Repositories;

public interface IWijzigingRepository
{
    Task<Wijziging> CreateAsync(Wijziging wijziging);
    Task<List<Wijziging>> GetAllAsync();
    Task<int> CountByActieAsync(string actie);
}
