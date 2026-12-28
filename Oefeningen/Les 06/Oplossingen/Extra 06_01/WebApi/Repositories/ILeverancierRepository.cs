using WebApi.Models;

namespace WebApi.Repositories;

public interface ILeverancierRepository
{
    Task<List<Leverancier>> GetAllAsync();
    Task<Leverancier?> GetByIdAsync(int id);
    Task<Leverancier> CreateAsync(Leverancier leverancier);
    Task DeleteAsync(int id);
    Task<List<Artikel>> GetArtikelenAsync(int leverancierId);
    Task<int> CountArtikelenAsync(int leverancierId);
    Task<bool> HeeftArtikelenAsync(int leverancierId);
}
