using WebApi.Models;

namespace WebApi.Repositories;

public interface IBestellingRepository : IGenericRepository<Bestelling>
{
    Task<bool> HeeftLijnenAsync(int bestellingId);
    Task<BestelFiche> GetFicheAsync(int bestellingId);
}
