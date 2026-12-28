using WebApi.Models;

namespace WebApi.Repositories;

public interface IBestellingRepository : IGenericRepository<Bestelling>
{
    Task<List<Bestelling>> GetBestellingenByKlantAsync(int klantId);
}
