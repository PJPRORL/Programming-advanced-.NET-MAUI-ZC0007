using WebApi.Models;

namespace WebApi.Repositories;

public interface IConcertRepository
{
    Task<List<Concert>> GetAllAsync();
    Task<Concert?> GetByIdAsync(int id);
    Task<Concert> CreateAsync(Concert concert);
    Task UpdateAsync(int id, Concert concert);
    Task DeleteAsync(int id);
    Task<List<Concert>> GetByZaalIdAsync(int zaalId);
    Task<List<Concert>> GetInPeriodeAsync(DateTime van, DateTime tot);
    Task<List<Ticket>> GetTicketsAsync(int concertId);
    Task<double> GetOmzetAsync(int concertId);
    Task<int> GetAantalVerkochtAsync(int concertId);
    Task<int?> GetVrijePlaatsenAsync(int concertId);
    Task<bool> ZaalBestaatAsync(int zaalId);
}
