using WebApi.Models;

namespace WebApi.Repositories;

public interface IFietsAccessoireRepository : IGenericRepository<FietsAccessoire>
{
    Task<List<FietsAccessoire>> GetByFietsIdAsync(int fietsId);
    Task<bool> BestaatKoppelingAsync(int fietsId, int accessoireId);
    Task<bool> HeeftKoppelingenAsync(int fietsId);
    Task VerplaatsAsync(int oudeFietsId, int nieuweFietsId);
    Task<double> GetUitrustingsPrijsAsync(int fietsId);
    Task<List<FietsAccessoire>> GetByAccessoireIdAsync(int accessoireId);
    Task<bool> HoortBijVerhuurdeFietsAsync(int accessoireId);
    Task<FietsAccessoire?> GetKoppelingMetDetailsAsync(int id);
}
