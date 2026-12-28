using WebApi.Repositories;

namespace WebApi.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly VentilatorContext _context;

    private IVentilatorRepository? _ventilatorRepository;
    private IWijzigingRepository? _wijzigingRepository;
    private IBehuizingRepository? _behuizingRepository;
    private ICompatibiliteitRepository? _compatibiliteitRepository;

    public UnitOfWork(VentilatorContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public IVentilatorRepository VentilatorRepository =>
        _ventilatorRepository ??= new VentilatorRepository(_context);

    public IWijzigingRepository WijzigingRepository =>
        _wijzigingRepository ??= new WijzigingRepository(_context);

    public IBehuizingRepository BehuizingRepository =>
        _behuizingRepository ??= new BehuizingRepository(_context);

    public ICompatibiliteitRepository CompatibiliteitRepository =>
        _compatibiliteitRepository ??= new CompatibiliteitRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
