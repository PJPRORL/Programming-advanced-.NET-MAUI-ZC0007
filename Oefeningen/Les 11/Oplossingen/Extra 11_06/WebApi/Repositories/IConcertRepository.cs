using WebApi.Models;

namespace WebApi.Repositories;

public interface IConcertRepository : IGenericRepository<Concert>
{
    Task<bool> HeeftTicketsAsync(int concertId);
    Task<List<Ticket>> GetTicketsAsync(int concertId);
    Task<double> GetOpbrengstAsync(int concertId);
    Task<Concert?> GetConcertMetTicketsAsync(int id);
    Task<List<Concert>> GetConcertenVanJaarAsync(int jaar);
    Task<int> AantalVerkochteTicketsAsync(int concertId);
}
