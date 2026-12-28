using WebApi.Models;

namespace WebApi.Repositories;

public interface ICompatibiliteitRepository
{
    Task<Compatibiliteit?> GetByIdAsync(int id);
    Task<Compatibiliteit> CreateAsync(Compatibiliteit compatibiliteit);
    Task<bool> BestaatKoppelingAsync(int behuizingId, int ventilatorId);
    Task<bool> HeeftKoppelingenAsync(int ventilatorId);
    Task VerplaatsAsync(int oudeVentilatorId, int nieuweVentilatorId);
}
