using WebApi.Models;

namespace WebApi.Repositories;

public interface ILaptopRepository : IGenericRepository<Laptop>
{
    Task<List<Laptop>> GetLaptopsByMerkAsync(string merk);
    Task<List<Laptop>> GetLaptopsByRamInGBAsync(int ramInGB);
    Task<List<Laptop>> GetLaptopsSortedByPrijsAsync(bool descending);
    Task<int> CountLaptopsByMerkAsync(string merk);
}
