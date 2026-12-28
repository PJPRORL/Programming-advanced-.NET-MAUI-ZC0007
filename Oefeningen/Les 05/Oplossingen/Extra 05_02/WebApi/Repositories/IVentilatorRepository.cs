using WebApi.Models;

namespace WebApi.Repositories;

public interface IVentilatorRepository
{
    Task<List<Ventilator>> GetAllAsync();
    Task<Ventilator?> GetByIdAsync(int id);
    Task<Ventilator> CreateAsync(Ventilator ventilator);
    Task UpdateAsync(int id, Ventilator ventilator);
    Task DeleteAsync(int id);
    Task<double> GetGemiddeldePrijsAsync();
    Task<double> GetLaagstePrijsAsync();
    Task<double> GetHoogstePrijsAsync();
    Task<double> GetGemiddeldePrijsByVerlichtingAsync(string verlichting);
}
