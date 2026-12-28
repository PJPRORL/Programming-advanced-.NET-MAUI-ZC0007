using ExamenRijschool.Repositories;

namespace ExamenRijschool.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly RijschoolContext _context;

    private IInstructeurRepository? _instructeurRepository;
    private ILeerlingRepository? _leerlingRepository;
    private IVoertuigRepository? _voertuigRepository;

    public UnitOfWork(RijschoolContext context)
    {
        _context = context;
    }

    // pas aanmaken als iemand erom vraagt
    public IInstructeurRepository InstructeurRepository =>
        _instructeurRepository ??= new InstructeurRepository(_context);

    public ILeerlingRepository LeerlingRepository =>
        _leerlingRepository ??= new LeerlingRepository(_context);

    public IVoertuigRepository VoertuigRepository =>
        _voertuigRepository ??= new VoertuigRepository(_context);

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
