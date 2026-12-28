using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    IArtikelRepository ArtikelRepository { get; }
    IGenericRepository<Leverancier> LeverancierRepository { get; }

    Task<int> SaveChangesAsync();
}
