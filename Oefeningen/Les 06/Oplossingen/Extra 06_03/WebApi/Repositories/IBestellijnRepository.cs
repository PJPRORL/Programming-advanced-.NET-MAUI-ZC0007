using WebApi.Models;

namespace WebApi.Repositories;

public interface IBestellijnRepository
{
    Task<List<Bestellijn>> GetActieveAsync();
    Task<List<Bestellijn>> GetAllesAsync();
    Task<Bestellijn?> GetByIdAsync(int id);
    Task<Bestellijn> CreateAsync(Bestellijn bestellijn);
    Task UpdateAsync(int id, Bestellijn bestellijn);
    Task SchrapAsync(int id);
    Task HerstelAsync(int id);
    Task SchrapAllesAsync();
    Task<double> GetTotaalActiefAsync();
    Task<BestelFiche> GetFicheAsync();
    Task<List<Bestellijn>> GetBovenAsync(double bedrag);
    Task<double> GetGemiddeldeLijnwaardeAsync();
    Task<bool> HasAnyActiefAsync();
    Task SchrapAllesVanBestellingAsync(int bestellingId);
    Task<bool> HasAnyActiefInBestellingAsync(int bestellingId);
    Task<int> CountActiefByKlantAsync(string klantnaam);
}
