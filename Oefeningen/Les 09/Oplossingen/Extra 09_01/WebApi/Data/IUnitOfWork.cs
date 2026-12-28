using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    IArtikelRepository ArtikelRepository { get; }
    ILeverancierRepository LeverancierRepository { get; }

    Task<int> SaveChangesAsync();
}
