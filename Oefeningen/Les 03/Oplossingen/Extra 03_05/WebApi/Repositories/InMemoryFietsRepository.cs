using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryFietsRepository : IFietsRepository
{
    private readonly List<Fiets> _fietsen = new List<Fiets>
    {
        new Fiets { Id = 1, Type = "stadsfiets", Framemaat = 53, PrijsPerDag = 12.00m, IsBeschikbaar = true },
        new Fiets { Id = 2, Type = "e-bike", Framemaat = 56, PrijsPerDag = 29.50m, IsBeschikbaar = true },
        new Fiets { Id = 3, Type = "racefiets", Framemaat = 58, PrijsPerDag = 22.00m, IsBeschikbaar = false },
        new Fiets { Id = 4, Type = "mountainbike", Framemaat = 48, PrijsPerDag = 18.00m, IsBeschikbaar = true }
    };

    public List<Fiets> GetAll()
    {
        return _fietsen;
    }

    public Fiets? GetById(int id)
    {
        return _fietsen.FirstOrDefault(x => x.Id == id);
    }

    public Fiets Create(Fiets fiets)
    {
        fiets.Id = _fietsen.Count == 0 ? 1 : _fietsen.Max(x => x.Id) + 1;
        _fietsen.Add(fiets);

        return fiets;
    }

    public void Update(int id, Fiets fiets)
    {
        Fiets? bestaand = GetById(id);

        if (bestaand != null)
        {
            bestaand.Type = fiets.Type;
            bestaand.Framemaat = fiets.Framemaat;
            bestaand.PrijsPerDag = fiets.PrijsPerDag;
            bestaand.IsBeschikbaar = fiets.IsBeschikbaar;
        }
    }

    public void Delete(int id)
    {
        Fiets? bestaand = GetById(id);

        if (bestaand != null)
        {
            _fietsen.Remove(bestaand);
        }
    }
}
