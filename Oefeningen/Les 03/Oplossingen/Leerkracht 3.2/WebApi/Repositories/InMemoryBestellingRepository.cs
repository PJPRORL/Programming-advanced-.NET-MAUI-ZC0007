using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryBestellingRepository : IBestellingRepository
{
    private readonly List<Bestelling> _bestellingen = new List<Bestelling>
    {
        new Bestelling { Id = 1, Naam = "Anna Jansen", Tafelnummer = 4, Gerechten = "Lasagne-Salade", Status = "Gereed" },
        new Bestelling { Id = 2, Naam = "Youssef Benali", Tafelnummer = 7, Gerechten = "Risotto-Gegrilde Groenten", Status = "Bereiden" },
        new Bestelling { Id = 3, Naam = "Maria De Smet", Tafelnummer = 2, Gerechten = "Pasta Carbonara", Status = "Gereed" }
    };

    public List<Bestelling> GetAll()
    {
        return _bestellingen;
    }

    public Bestelling? GetById(int id)
    {
        return _bestellingen.FirstOrDefault(x => x.Id == id);
    }

    public Bestelling Create(Bestelling bestelling)
    {
        bestelling.Id = _bestellingen.Count == 0 ? 1 : _bestellingen.Max(x => x.Id) + 1;
        _bestellingen.Add(bestelling);

        return bestelling;
    }

    public void Update(int id, Bestelling bestelling)
    {
        Bestelling? bestaand = GetById(id);

        if (bestaand != null)
        {
            bestaand.Naam = bestelling.Naam;
            bestaand.Tafelnummer = bestelling.Tafelnummer;
            bestaand.Gerechten = bestelling.Gerechten;
            bestaand.Status = bestelling.Status;
        }
    }

    public void Delete(int id)
    {
        Bestelling? bestaand = GetById(id);

        if (bestaand != null)
        {
            _bestellingen.Remove(bestaand);
        }
    }
}
