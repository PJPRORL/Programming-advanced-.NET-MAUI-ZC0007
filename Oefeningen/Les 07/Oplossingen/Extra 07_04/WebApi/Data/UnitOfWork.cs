using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AsielContext _context;

    private IDierRepository? _dierRepository;
    private IGenericRepository<Verblijf>? _verblijfRepository;

    public UnitOfWork(AsielContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public IDierRepository DierRepository =>
        _dierRepository ??= new DierRepository(_context);

    public IGenericRepository<Verblijf> VerblijfRepository =>
        _verblijfRepository ??= new GenericRepository<Verblijf>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
