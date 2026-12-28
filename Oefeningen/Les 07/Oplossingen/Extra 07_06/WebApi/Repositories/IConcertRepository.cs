using WebApi.Models;

namespace WebApi.Repositories;

public interface IConcertRepository : IGenericRepository<Concert>
{
    Task<bool> HeeftTicketsAsync(int concertId);
    Task<List<Ticket>> GetTicketsAsync(int concertId);
    Task<double> GetOpbrengstAsync(int concertId);
}
