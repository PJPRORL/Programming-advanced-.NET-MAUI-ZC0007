using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ElektroniXContext _context;

    private IGenericRepository<Klant>? _klantRepository;
    private IGenericRepository<Product>? _productRepository;

    public UnitOfWork(ElektroniXContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public IGenericRepository<Klant> KlantRepository =>
        _klantRepository ??= new GenericRepository<Klant>(_context);

    public IGenericRepository<Product> ProductRepository =>
        _productRepository ??= new GenericRepository<Product>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
