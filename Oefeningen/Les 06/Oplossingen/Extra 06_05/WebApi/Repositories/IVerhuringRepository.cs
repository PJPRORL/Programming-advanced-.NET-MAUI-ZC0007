using WebApi.Models;

namespace WebApi.Repositories;

public interface IVerhuringRepository
{
    Task<Verhuring> CreateAsync(Verhuring verhuring);
    Task<List<Verhuring>> GetAllAsync();
    Task<int> CountByFietsAsync(int fietsId);
}
