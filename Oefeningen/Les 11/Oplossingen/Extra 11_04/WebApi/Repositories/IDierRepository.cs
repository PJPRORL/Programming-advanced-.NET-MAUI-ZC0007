using WebApi.Models;

namespace WebApi.Repositories;

public interface IDierRepository : IGenericRepository<Dier>
{
    Task<List<Dier>> GetBySoortAsync(string soort);
    Task<List<Dier>> GetJongAsync();
    Task<List<Dier>> ZoekAsync(string tekst);
    Task<List<string>> GetSoortenAsync();
    Task<List<Dier>> GetSortedByLeeftijdAsync(bool descending);
    Task<int> CountBySoortAsync(string soort);
    Task<bool> HasAnyWithSoortAsync(string soort);
    Task<double> GetGemiddeldeLeeftijdAsync();
    Task<double> GetGemiddeldeLeeftijdBySoortAsync(string soort);
    Task<int> GetJongsteLeeftijdAsync();
    Task<int> GetOudsteLeeftijdAsync();
    Task<List<Dier>> GetByVerblijfAsync(int verblijfId);
    Task<int> CountByVerblijfAsync(int verblijfId);
    Task<bool> HasAnyInVerblijfAsync(int verblijfId);
    Task<Dier?> GetDierMetVerblijfAsync(int id);
}
