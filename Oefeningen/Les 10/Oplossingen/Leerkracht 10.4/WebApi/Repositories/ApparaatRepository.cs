using WebApi.Models;

namespace WebApi.Repositories;

public class ApparaatRepository : IApparaatRepository
{
    private readonly List<Apparaat> _apparaten = new List<Apparaat>
    {
        new Apparaat { Id = 1, Naam = "3D-printer", Dagprijs = 25.00m, Beschikbaar = true },
        new Apparaat { Id = 2, Naam = "Lasersnijder", Dagprijs = 40.00m, Beschikbaar = true }
    };

    public Apparaat? GetById(int id)
    {
        return _apparaten.FirstOrDefault(a => a.Id == id);
    }
}
