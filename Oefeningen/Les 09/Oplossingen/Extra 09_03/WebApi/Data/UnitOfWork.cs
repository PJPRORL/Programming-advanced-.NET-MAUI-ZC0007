using WebApi.Repositories;

namespace WebApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly BestellijnContext _context;

    private IBestellijnRepository? _bestellijnRepository;
    private IBestellingRepository? _bestellingRepository;

    public UnitOfWork(BestellijnContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public IBestellijnRepository BestellijnRepository =>
        _bestellijnRepository ??= new BestellijnRepository(_context);

    public IBestellingRepository BestellingRepository =>
        _bestellingRepository ??= new BestellingRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
