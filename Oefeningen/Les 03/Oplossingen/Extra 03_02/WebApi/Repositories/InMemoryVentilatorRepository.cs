using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryVentilatorRepository : IVentilatorRepository
{
    private readonly List<Ventilator> _ventilatoren = new List<Ventilator>
    {
        new Ventilator { Id = 1, Merk = "Noctua", AfmetingInMm = 120, Verlichting = "geen", Prijs = 29.90m },
        new Ventilator { Id = 2, Merk = "be quiet!", AfmetingInMm = 140, Verlichting = "geen", Prijs = 24.90m },
        new Ventilator { Id = 3, Merk = "Corsair", AfmetingInMm = 120, Verlichting = "RGB", Prijs = 34.90m },
        new Ventilator { Id = 4, Merk = "Arctic", AfmetingInMm = 140, Verlichting = "ARGB", Prijs = 14.90m }
    };

    public List<Ventilator> GetAll()
    {
        return _ventilatoren;
    }

    public Ventilator? GetById(int id)
    {
        return _ventilatoren.FirstOrDefault(x => x.Id == id);
    }

    public Ventilator Create(Ventilator ventilator)
    {
        ventilator.Id = _ventilatoren.Count == 0 ? 1 : _ventilatoren.Max(x => x.Id) + 1;
        _ventilatoren.Add(ventilator);

        return ventilator;
    }

    public void Update(int id, Ventilator ventilator)
    {
        Ventilator? bestaand = GetById(id);

        if (bestaand != null)
        {
            bestaand.Merk = ventilator.Merk;
            bestaand.AfmetingInMm = ventilator.AfmetingInMm;
            bestaand.Verlichting = ventilator.Verlichting;
            bestaand.Prijs = ventilator.Prijs;
        }
    }

    public void Delete(int id)
    {
        Ventilator? bestaand = GetById(id);

        if (bestaand != null)
        {
            _ventilatoren.Remove(bestaand);
        }
    }
}
