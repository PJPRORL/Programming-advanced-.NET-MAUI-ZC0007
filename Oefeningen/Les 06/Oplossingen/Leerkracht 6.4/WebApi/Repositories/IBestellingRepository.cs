using WebApi.Models;

namespace WebApi.Repositories;

public interface IBestellingRepository
{
    // CRUD-methodes
    Task<Bestelling> CreateAsync(Bestelling bestelling);
    Task DeleteAsync(int id);
    Task<List<Bestelling>> GetAllAsync();
    Task<Bestelling?> GetByIdAsync(int id);
    Task UpdateAsync(int id, Bestelling bestelling);

    // Query-methodes
    Task<List<Bestelling>> GetByKlantIdAsync(int klantId);
    Task<List<OrderLijn>> GetOrderLijnenAsync(int bestellingId);
    Task<double> GetTotaalPrijsAsync(int bestellingId);
}
