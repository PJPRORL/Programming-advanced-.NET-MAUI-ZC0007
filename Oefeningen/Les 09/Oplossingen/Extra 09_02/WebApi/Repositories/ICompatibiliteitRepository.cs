using WebApi.Models;

namespace WebApi.Repositories;

public interface ICompatibiliteitRepository : IGenericRepository<Compatibiliteit>
{
    Task<bool> BestaatKoppelingAsync(int behuizingId, int ventilatorId);
    Task<bool> HeeftKoppelingenAsync(int ventilatorId);
    Task VerplaatsAsync(int oudeVentilatorId, int nieuweVentilatorId);
    Task<Compatibiliteit?> GetCompatibiliteitMetDetailsAsync(int id);
}
