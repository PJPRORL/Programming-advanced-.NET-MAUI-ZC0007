using WebApi.DTOs.Bestellingen;
using WebApi.Models;

namespace WebApi.Repositories;

public interface IBestellijnRepository : IGenericRepository<Bestellijn>
{
    Task<List<Bestellijn>> GetActieveAsync();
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
    Task<Bestellijn?> GetActiefByIdAsync(int id);
    Task<Bestellijn?> GetActieveLijnMetBestellingAsync(int id);
}
