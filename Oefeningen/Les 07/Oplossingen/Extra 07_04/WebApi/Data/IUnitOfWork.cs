using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    IDierRepository DierRepository { get; }
    IGenericRepository<Verblijf> VerblijfRepository { get; }

    Task<int> SaveChangesAsync();
}
