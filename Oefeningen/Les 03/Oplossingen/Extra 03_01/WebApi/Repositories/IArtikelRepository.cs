using WebApi.Models;

namespace WebApi.Repositories;

public interface IArtikelRepository
{
    List<Artikel> GetAll();
    Artikel? GetById(int id);
    List<Artikel> GetBySoort(string soort);
    List<Artikel> GetVoorradig();
    List<Artikel> GetByMerk(string merk);
}
