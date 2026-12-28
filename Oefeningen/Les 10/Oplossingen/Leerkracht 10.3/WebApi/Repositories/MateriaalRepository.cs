using WebApi.Models;

namespace WebApi.Repositories;

public class MateriaalRepository : IMateriaalRepository
{
    private readonly List<Materiaal> _materialen = new List<Materiaal>
    {
        new Materiaal { Id = 1, Naam = "Projector" },
        new Materiaal { Id = 2, Naam = "Microfoon" }
    };

    public Materiaal? GetById(int id)
    {
        return _materialen.FirstOrDefault(m => m.Id == id);
    }
}
