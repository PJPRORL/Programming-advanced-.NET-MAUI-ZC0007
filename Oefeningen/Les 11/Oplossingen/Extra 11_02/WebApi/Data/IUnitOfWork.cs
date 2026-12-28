using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    IVentilatorRepository VentilatorRepository { get; }
    IWijzigingRepository WijzigingRepository { get; }
    IBehuizingRepository BehuizingRepository { get; }
    ICompatibiliteitRepository CompatibiliteitRepository { get; }

    Task<int> SaveChangesAsync();
}
