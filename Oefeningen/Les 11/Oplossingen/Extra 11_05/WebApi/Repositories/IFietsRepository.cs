using WebApi.Models;

namespace WebApi.Repositories;

public interface IFietsRepository : IGenericRepository<Fiets>
{
    Task SetBeschikbaarAsync(int id, bool isBeschikbaar);
    Task<List<Fiets>> GetBeschikbaarAsync();
    Task<List<string>> GetTypesAsync();
    Task<List<Fiets>> GetSortedByPrijsAsync(bool descending);
    Task<int> CountBeschikbaarAsync();
    Task<double> GetGemiddeldePrijsAsync();
    Task<double> GetLaagstePrijsAsync();
    Task<double> GetHoogstePrijsAsync();
    Task<Fiets?> GetFietsMetUitrustingAsync(int id);
}
