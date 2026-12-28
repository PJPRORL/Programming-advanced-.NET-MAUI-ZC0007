using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly HerstelplaatsContext _context;

    private IHerstellingRepository? _herstellingRepository;
    private IOnderdeelRepository? _onderdeelRepository;
    private IGenericRepository<Technieker>? _techniekerRepository;
    private IGenericRepository<HerstelOnderdeel>? _herstelOnderdeelRepository;

    public UnitOfWork(HerstelplaatsContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public IHerstellingRepository HerstellingRepository =>
        _herstellingRepository ??= new HerstellingRepository(_context);

    public IOnderdeelRepository OnderdeelRepository =>
        _onderdeelRepository ??= new OnderdeelRepository(_context);

    public IGenericRepository<Technieker> TechniekerRepository =>
        _techniekerRepository ??= new GenericRepository<Technieker>(_context);

    public IGenericRepository<HerstelOnderdeel> HerstelOnderdeelRepository =>
        _herstelOnderdeelRepository ??= new GenericRepository<HerstelOnderdeel>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
