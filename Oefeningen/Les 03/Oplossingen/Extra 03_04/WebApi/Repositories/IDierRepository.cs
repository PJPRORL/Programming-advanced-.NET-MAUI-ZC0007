using WebApi.Models;

namespace WebApi.Repositories;

public interface IDierRepository
{
    List<Dier> GetAll();
    Dier? GetById(int id);
    List<Dier> GetBySoort(string soort);
    List<Dier> GetJong();
    List<Dier> ZoekOpNaam(string tekst);
}
