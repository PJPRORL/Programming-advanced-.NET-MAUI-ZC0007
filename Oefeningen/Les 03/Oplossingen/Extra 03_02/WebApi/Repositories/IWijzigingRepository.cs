using WebApi.Models;

namespace WebApi.Repositories;

public interface IWijzigingRepository
{
    void Create(Wijziging wijziging);
    List<Wijziging> GetAll();
}
