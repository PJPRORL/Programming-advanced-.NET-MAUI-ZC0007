using WebApi.Repositories;

namespace WebApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AsielContext _context;

    private IDierRepository? _dierRepository;
    private IVerblijfRepository? _verblijfRepository;

    public UnitOfWork(AsielContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public IDierRepository DierRepository =>
        _dierRepository ??= new DierRepository(_context);

    public IVerblijfRepository VerblijfRepository =>
        _verblijfRepository ??= new VerblijfRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
