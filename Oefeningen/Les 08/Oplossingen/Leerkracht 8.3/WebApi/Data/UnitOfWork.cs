using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ElektroniXContext _context;

    private IKlantRepository? _klantRepository;
    private IGenericRepository<Bestelling>? _bestellingRepository;
    private IGenericRepository<Product>? _productRepository;
    private IGenericRepository<OrderLijn>? _orderLijnRepository;

    public UnitOfWork(ElektroniXContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public IKlantRepository KlantRepository =>
        _klantRepository ??= new KlantRepository(_context);

    public IGenericRepository<Bestelling> BestellingRepository =>
        _bestellingRepository ??= new GenericRepository<Bestelling>(_context);

    public IGenericRepository<Product> ProductRepository =>
        _productRepository ??= new GenericRepository<Product>(_context);

    public IGenericRepository<OrderLijn> OrderLijnRepository =>
        _orderLijnRepository ??= new GenericRepository<OrderLijn>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
