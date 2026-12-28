using WebApi.Repositories;

namespace WebApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ConcertzaalContext _context;

    private ITicketRepository? _ticketRepository;
    private IConcertRepository? _concertRepository;

    public UnitOfWork(ConcertzaalContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public ITicketRepository TicketRepository =>
        _ticketRepository ??= new TicketRepository(_context);

    public IConcertRepository ConcertRepository =>
        _concertRepository ??= new ConcertRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
