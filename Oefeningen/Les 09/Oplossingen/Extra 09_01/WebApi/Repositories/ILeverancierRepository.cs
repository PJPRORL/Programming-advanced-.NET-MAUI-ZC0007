using WebApi.Models;

namespace WebApi.Repositories;

public interface ILeverancierRepository : IGenericRepository<Leverancier>
{
    Task<Leverancier?> GetLeverancierMetArtikelenAsync(int id);
    Task<List<Leverancier>> GetLeveranciersMetArtikelenAsync();
}
