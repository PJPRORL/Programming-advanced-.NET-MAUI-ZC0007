using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    ITicketRepository TicketRepository { get; }
    IConcertRepository ConcertRepository { get; }

    Task<int> SaveChangesAsync();
}
