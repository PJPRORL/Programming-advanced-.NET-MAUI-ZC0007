using WebApi.Models;

namespace WebApi.Repositories;

public interface IArtikelRepository
{
    Task<List<Artikel>> GetAllAsync();
    Task<Artikel?> GetByIdAsync(int id);
    Task<List<Artikel>> GetBySoortAsync(string soort);
    Task<List<Artikel>> GetVoorradigAsync();
    Task<List<Artikel>> GetByMerkAsync(string merk);
    Task<List<string>> GetMerkenAsync();
    Task<List<Artikel>> GetSortedByPrijsAsync(bool descending);
    Task<int> CountBySoortAsync(string soort);
    Task<bool> HasAnyVanMerkAsync(string merk);
}
