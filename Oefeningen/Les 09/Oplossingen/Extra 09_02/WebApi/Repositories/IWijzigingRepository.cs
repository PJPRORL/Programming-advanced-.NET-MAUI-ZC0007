using WebApi.Models;

namespace WebApi.Repositories;

public interface IWijzigingRepository : IGenericRepository<Wijziging>
{
    Task<int> CountByActieAsync(string actie);
    Task<List<Wijziging>> GetHistoriekAsync();
}
