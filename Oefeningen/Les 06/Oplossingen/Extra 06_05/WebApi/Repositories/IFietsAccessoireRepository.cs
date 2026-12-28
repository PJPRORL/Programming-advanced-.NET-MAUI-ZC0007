using WebApi.Models;

namespace WebApi.Repositories;

public interface IFietsAccessoireRepository
{
    Task<FietsAccessoire?> GetByIdAsync(int id);
    Task<FietsAccessoire> CreateAsync(FietsAccessoire fietsAccessoire);
    Task<List<FietsAccessoire>> GetByFietsIdAsync(int fietsId);
    Task<bool> BestaatKoppelingAsync(int fietsId, int accessoireId);
    Task<bool> HeeftKoppelingenAsync(int fietsId);
    Task VerplaatsAsync(int oudeFietsId, int nieuweFietsId);
    Task<double> GetUitrustingsPrijsAsync(int fietsId);
}
