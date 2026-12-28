using WebApi.DTOs.Bestellingen;
using WebApi.Models;

namespace WebApi.Repositories;

public interface IBestellingRepository : IGenericRepository<Bestelling>
{
    Task<bool> HeeftLijnenAsync(int bestellingId);
    Task<BestelFiche> GetFicheAsync(int bestellingId);
    Task<Bestelling?> GetBestellingMetLijnenAsync(int id);
    Task<List<Bestelling>> GetBestellingenVanKlantAsync(string klantnaam);
    Task<bool> ReferentieBestaatAsync(string referentie);
    Task<int> AantalBestellingenVanKlantAsync(string klantnaam);
}
