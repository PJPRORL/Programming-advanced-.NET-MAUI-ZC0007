using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    IBestellijnRepository BestellijnRepository { get; }
    IBestellingRepository BestellingRepository { get; }

    Task<int> SaveChangesAsync();
}
