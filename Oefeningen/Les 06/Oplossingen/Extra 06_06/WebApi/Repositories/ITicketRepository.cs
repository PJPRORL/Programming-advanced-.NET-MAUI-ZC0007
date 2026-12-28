using WebApi.Models;

namespace WebApi.Repositories;

public interface ITicketRepository
{
    Task<List<Ticket>> GetGeldigeAsync();
    Task<List<Ticket>> GetAllesAsync();
    Task<Ticket?> GetByIdAsync(int id);
    Task<Ticket> CreateAsync(Ticket ticket);
    Task UpdateAsync(int id, Ticket ticket);
    Task AnnuleerAsync(int id);
    Task HerstelAsync(int id);
    Task VerhuisAsync(int id, int rij, int stoel);
    Task<bool> IsPlaatsBezetAsync(int concertId, int rij, int stoel, int behalveId);
    Task<double> GetOpbrengstAsync();
    Task<List<Ticket>> GetByRijAsync(int rij);
    Task<int> CountByRijAsync(int rij);
    Task<double> GetGemiddeldePrijsAsync();
    Task<List<Ticket>> GetSortedByPrijsAsync(bool descending);
}
