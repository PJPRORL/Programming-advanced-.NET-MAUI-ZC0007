using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryEvenementRepository : IEvenementRepository
{
    private readonly List<Evenement> _evenementen = new List<Evenement>
    {
        new Evenement { Id = 1, Naam = "Summer Music Festival", Locatie = "Antwerpen", Datum = "15-07-2026", MaxDeelnemers = 5000, GeregistreerdeDeelnemers = 3200 },
        new Evenement { Id = 2, Naam = "Culinaire Dagen", Locatie = "Brugge", Datum = "22-08-2026", MaxDeelnemers = 200, GeregistreerdeDeelnemers = 145 },
        new Evenement { Id = 3, Naam = "Tech Conference", Locatie = "Gent", Datum = "10-09-2026", MaxDeelnemers = 300, GeregistreerdeDeelnemers = 300 }
    };

    public List<Evenement> GetAll()
    {
        return _evenementen;
    }

    public Evenement? GetById(int id)
    {
        return _evenementen.FirstOrDefault(x => x.Id == id);
    }

    public List<Evenement>? GetByLocatie(string locatie)
    {
        return _evenementen
            .Where(x => x.Locatie.Equals(locatie, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public Evenement Create(Evenement evenement)
    {
        evenement.Id = _evenementen.Count == 0 ? 1 : _evenementen.Max(x => x.Id) + 1;
        _evenementen.Add(evenement);

        return evenement;
    }

    public void Update(int id, Evenement evenement)
    {
        Evenement? bestaand = GetById(id);

        if (bestaand != null)
        {
            bestaand.Naam = evenement.Naam;
            bestaand.Locatie = evenement.Locatie;
            bestaand.Datum = evenement.Datum;
            bestaand.MaxDeelnemers = evenement.MaxDeelnemers;
            bestaand.GeregistreerdeDeelnemers = evenement.GeregistreerdeDeelnemers;
        }
    }

    public void Delete(int id)
    {
        Evenement? bestaand = GetById(id);

        if (bestaand != null)
        {
            _evenementen.Remove(bestaand);
        }
    }
}
