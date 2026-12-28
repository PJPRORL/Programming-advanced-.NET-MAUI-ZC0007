using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryDierRepository : IDierRepository
{
    private readonly List<Dier> _dieren = new List<Dier>
    {
        new Dier { Id = 1, Naam = "Bo", Soort = "hond", LeeftijdInJaren = 6, Verblijfsnummer = 12 },
        new Dier { Id = 2, Naam = "Luna", Soort = "hond", LeeftijdInJaren = 1, Verblijfsnummer = 14 },
        new Dier { Id = 3, Naam = "Minou", Soort = "kat", LeeftijdInJaren = 9, Verblijfsnummer = 3 },
        new Dier { Id = 4, Naam = "Pluis", Soort = "kat", LeeftijdInJaren = 0, Verblijfsnummer = 4 },
        new Dier { Id = 5, Naam = "Snuf", Soort = "konijn", LeeftijdInJaren = 3, Verblijfsnummer = 21 },
        new Dier { Id = 6, Naam = "Kiwi", Soort = "parkiet", LeeftijdInJaren = 2, Verblijfsnummer = 30 }
    };

    public List<Dier> GetAll()
    {
        return _dieren;
    }

    public Dier? GetById(int id)
    {
        return _dieren.FirstOrDefault(d => d.Id == id);
    }

    public List<Dier> GetBySoort(string soort)
    {
        return _dieren
            .Where(d => d.Soort.Equals(soort, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Dier> GetJong()
    {
        return _dieren.Where(d => d.LeeftijdInJaren < 2).ToList();
    }

    public List<Dier> ZoekOpNaam(string tekst)
    {
        return _dieren
            .Where(d => d.Naam.Contains(tekst, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
