using WebApi.Models;

namespace WebApi.Repositories;

public interface IArtikelRepository : IGenericRepository<Artikel>
{
    Task<List<Artikel>> GetBySoortAsync(string soort);
    Task<List<Artikel>> GetVoorradigAsync();
    Task<List<Artikel>> GetByMerkAsync(string merk);
    Task<List<string>> GetMerkenAsync();
    Task<List<Artikel>> GetSortedByPrijsAsync(bool descending);
    Task<int> CountBySoortAsync(string soort);
    Task<bool> HasAnyVanMerkAsync(string merk);
    Task<List<Artikel>> GetByLeverancierAsync(int leverancierId);
    Task<int> CountByLeverancierAsync(int leverancierId);
    Task<bool> HasAnyVanLeverancierAsync(int leverancierId);
    Task<Artikel?> GetArtikelMetLeverancierAsync(int id);
}
