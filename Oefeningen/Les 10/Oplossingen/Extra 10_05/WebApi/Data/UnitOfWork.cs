using WebApi.Repositories;

namespace WebApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly FietsverhuurContext _context;

    private IFietsRepository? _fietsRepository;
    private IVerhuringRepository? _verhuringRepository;
    private IAccessoireRepository? _accessoireRepository;
    private IFietsAccessoireRepository? _fietsAccessoireRepository;

    public UnitOfWork(FietsverhuurContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public IFietsRepository FietsRepository =>
        _fietsRepository ??= new FietsRepository(_context);

    public IVerhuringRepository VerhuringRepository =>
        _verhuringRepository ??= new VerhuringRepository(_context);

    public IAccessoireRepository AccessoireRepository =>
        _accessoireRepository ??= new AccessoireRepository(_context);

    public IFietsAccessoireRepository FietsAccessoireRepository =>
        _fietsAccessoireRepository ??= new FietsAccessoireRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
