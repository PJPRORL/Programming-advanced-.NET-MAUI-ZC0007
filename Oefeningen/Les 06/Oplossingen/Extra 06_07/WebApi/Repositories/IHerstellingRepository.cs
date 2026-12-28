using WebApi.Models;

namespace WebApi.Repositories;

public interface IHerstellingRepository
{
    // CRUD-methodes
    Task<Herstelling> CreateAsync(Herstelling herstelling);
    Task DeleteAsync(int id);
    Task<List<Herstelling>> GetAllAsync();
    Task<Herstelling?> GetByIdAsync(int id);
    Task UpdateAsync(int id, Herstelling herstelling);

    // Query-methodes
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

    // uit hoofdstuk 6
    Task<List<Herstelling>> GetByTechniekerIdAsync(int techniekerId);
    Task<List<HerstelOnderdeel>> GetHerstelOnderdelenAsync(int herstellingId);
    Task<double> GetTotaalPrijsAsync(int herstellingId);
    Task<bool> TechniekerBestaatAsync(int techniekerId);
    Task<bool> HeeftOnderdelenAsync(int herstellingId);
}
