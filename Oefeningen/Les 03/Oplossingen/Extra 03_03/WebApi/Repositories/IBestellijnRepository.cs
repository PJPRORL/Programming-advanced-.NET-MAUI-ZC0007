using WebApi.Models;

namespace WebApi.Repositories;

public interface IBestellijnRepository
{
    List<Bestellijn> GetAll();
    List<Bestellijn> GetActief();
    Bestellijn? GetById(int id);
    Bestellijn Create(Bestellijn lijn);
    void Update(int id, Bestellijn lijn);
}
