using ExamenNovember.Models;

namespace ExamenNovember.Repositories;

public interface IKlasRepository
{
    Task<List<Klas>> GetAllAsync();
    Task<Klas?> GetByIdAsync(int id);
    Task<Klas> CreateAsync(Klas klas);
    Task UpdateAsync(int id, Klas klas);
    Task DeleteAsync(int id);
    Task<bool> HeeftStudentenAsync(int id);
}
