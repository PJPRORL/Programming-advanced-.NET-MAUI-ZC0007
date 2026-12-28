using WebApi.Models;

namespace WebApi.Repositories;

public interface IFietsRepository
{
    Task<Fiets> CreateAsync(Fiets fiets);
    Task DeleteAsync(int id);
    Task<List<Fiets>> GetAllAsync();
    Task<Fiets?> GetByIdAsync(int id);
    Task UpdateAsync(int id, Fiets fiets);
    Task SetBeschikbaarAsync(int id, bool isBeschikbaar);
    Task<List<Fiets>> GetBeschikbaarAsync();
    Task<List<string>> GetTypesAsync();
    Task<List<Fiets>> GetSortedByPrijsAsync(bool descending);
    Task<int> CountBeschikbaarAsync();
    Task<double> GetGemiddeldePrijsAsync();
    Task<double> GetLaagstePrijsAsync();
    Task<double> GetHoogstePrijsAsync();
}
