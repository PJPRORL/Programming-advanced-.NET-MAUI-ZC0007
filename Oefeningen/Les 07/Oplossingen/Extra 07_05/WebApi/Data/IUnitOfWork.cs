using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Data;

public interface IUnitOfWork
{
    IFietsRepository FietsRepository { get; }
    IVerhuringRepository VerhuringRepository { get; }
    IGenericRepository<Accessoire> AccessoireRepository { get; }
    IFietsAccessoireRepository FietsAccessoireRepository { get; }

    Task<int> SaveChangesAsync();
}
