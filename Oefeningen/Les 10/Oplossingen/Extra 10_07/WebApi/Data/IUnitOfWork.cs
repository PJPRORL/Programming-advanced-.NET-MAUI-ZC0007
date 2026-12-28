using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    IHerstellingRepository HerstellingRepository { get; }
    IOnderdeelRepository OnderdeelRepository { get; }
    ITechniekerRepository TechniekerRepository { get; }
    IGenericRepository<HerstelOnderdeel> HerstelOnderdeelRepository { get; }

    Task<int> SaveChangesAsync();
}
