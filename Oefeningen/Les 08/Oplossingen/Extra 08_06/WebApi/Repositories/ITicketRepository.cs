using WebApi.Models;

namespace WebApi.Repositories;

public interface ITicketRepository : IGenericRepository<Ticket>
{
    Task<List<Ticket>> GetGeldigeAsync();
    Task AnnuleerAsync(int id);
    Task HerstelAsync(int id);
    Task VerhuisAsync(int id, int rij, int stoel);
    Task<bool> IsPlaatsBezetAsync(int concertId, int rij, int stoel, int behalveId);
    Task<double> GetOpbrengstAsync();
    Task<List<Ticket>> GetByRijAsync(int rij);
    Task<int> CountByRijAsync(int rij);
    Task<double> GetGemiddeldePrijsAsync();
    Task<List<Ticket>> GetSortedByPrijsAsync(bool descending);
    Task<Ticket?> GetGeldigByIdAsync(int id);
    Task<Ticket?> GetGeldigTicketMetConcertAsync(int id);
}
