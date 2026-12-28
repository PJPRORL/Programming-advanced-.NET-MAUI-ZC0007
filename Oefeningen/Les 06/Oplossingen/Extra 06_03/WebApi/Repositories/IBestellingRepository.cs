using WebApi.Models;

namespace WebApi.Repositories;

public interface IBestellingRepository
{
    Task<List<Bestelling>> GetAllAsync();
    Task<Bestelling?> GetByIdAsync(int id);
    Task<Bestelling> CreateAsync(Bestelling bestelling);
    Task DeleteAsync(int id);
    Task<bool> HeeftLijnenAsync(int bestellingId);
    Task<BestelFiche> GetFicheAsync(int bestellingId);
}
