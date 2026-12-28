using WebApi.Models;

namespace WebApi.Repositories;

public interface IFietsRepository
{
    List<Fiets> GetAll();
    Fiets? GetById(int id);
    Fiets Create(Fiets fiets);
    void Update(int id, Fiets fiets);
    void Delete(int id);
}
