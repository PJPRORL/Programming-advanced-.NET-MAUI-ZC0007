using WebApi.Models;

namespace WebApi.Repositories;

public interface IHerstellingRepository : IGenericRepository<Herstelling>
{
    Task<List<Herstelling>> GetByStatusAsync(string status);
    Task<List<Herstelling>> GetSortedByKostprijsAsync(bool descending);
    Task<List<Herstelling>> GetDuurderDanAsync(double bedrag);
    Task<List<string>> GetToestellenAsync();
    Task<double> GetOmzetAsync();
    Task<double> GetGemiddeldeKostprijsAsync();
    Task<double> GetGemiddeldeKostprijsByStatusAsync(string status);
    Task<double> GetLaagsteKostprijsAsync();
    Task<double> GetHoogsteKostprijsAsync();
    Task<int> CountByStatusAsync(string status);
    Task<bool> HasAnyWithStatusAsync(string status);
    Task<List<Herstelling>> GetByTechniekerIdAsync(int techniekerId);
    Task<List<HerstelOnderdeel>> GetHerstelOnderdelenAsync(int herstellingId);
    Task<double> GetTotaalPrijsAsync(int herstellingId);
    Task<bool> HeeftOnderdelenAsync(int herstellingId);
    Task<Herstelling?> GetHerstellingMetTechniekerAsync(int id);
    Task<Herstelling?> GetHerstellingMetDetailsAsync(int id);
    Task<int> CountOpenByTechniekerAsync(int techniekerId);
}
