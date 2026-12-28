using WebApi.Models;

namespace WebApi.Repositories;

public interface IVentilatorRepository : IGenericRepository<Ventilator>
{
    Task<double> GetGemiddeldePrijsAsync();
    Task<double> GetLaagstePrijsAsync();
    Task<double> GetHoogstePrijsAsync();
    Task<double> GetGemiddeldePrijsByVerlichtingAsync(string verlichting);
    Task<Ventilator?> GetVentilatorMetBehuizingenAsync(int id);
}
