using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    IFietsRepository FietsRepository { get; }
    IVerhuringRepository VerhuringRepository { get; }
    IAccessoireRepository AccessoireRepository { get; }
    IFietsAccessoireRepository FietsAccessoireRepository { get; }

    Task<int> SaveChangesAsync();
}
