using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly ArtikelContext _context;

    private IArtikelRepository? _artikelRepository;
    private IGenericRepository<Leverancier>? _leverancierRepository;

    public UnitOfWork(ArtikelContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public IArtikelRepository ArtikelRepository =>
        _artikelRepository ??= new ArtikelRepository(_context);

    public IGenericRepository<Leverancier> LeverancierRepository =>
        _leverancierRepository ??= new GenericRepository<Leverancier>(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
