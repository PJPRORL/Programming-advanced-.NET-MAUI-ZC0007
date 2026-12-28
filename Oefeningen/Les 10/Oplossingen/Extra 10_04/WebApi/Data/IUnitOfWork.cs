using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    IDierRepository DierRepository { get; }
    IVerblijfRepository VerblijfRepository { get; }

    Task<int> SaveChangesAsync();
}
