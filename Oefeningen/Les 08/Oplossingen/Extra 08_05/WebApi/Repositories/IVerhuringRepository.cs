using WebApi.Models;

namespace WebApi.Repositories;

public interface IVerhuringRepository : IGenericRepository<Verhuring>
{
    Task<int> CountByFietsAsync(int fietsId);
    Task<List<Verhuring>> GetHistoriekAsync();
}
