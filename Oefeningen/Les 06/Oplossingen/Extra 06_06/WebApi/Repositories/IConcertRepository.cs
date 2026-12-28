using WebApi.Models;

namespace WebApi.Repositories;

public interface IConcertRepository
{
    Task<List<Concert>> GetAllAsync();
    Task<Concert?> GetByIdAsync(int id);
    Task<Concert> CreateAsync(Concert concert);
    Task DeleteAsync(int id);
    Task<bool> HeeftTicketsAsync(int concertId);
    Task<List<Ticket>> GetTicketsAsync(int concertId);
    Task<double> GetOpbrengstAsync(int concertId);
}
