using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryBestellijnRepository : IBestellijnRepository
{
    private readonly List<Bestellijn> _lijnen = Startlijst.Maak();

    public List<Bestellijn> GetAll()
    {
        return _lijnen;
    }

    public List<Bestellijn> GetActief()
    {
        return _lijnen.Where(x => x.IsActief).ToList();
    }

    public Bestellijn? GetById(int id)
    {
        return _lijnen.FirstOrDefault(x => x.Id == id);
    }

    public Bestellijn Create(Bestellijn lijn)
    {
        lijn.Id = _lijnen.Count == 0 ? 1 : _lijnen.Max(x => x.Id) + 1;
        _lijnen.Add(lijn);

        return lijn;
    }

    public void Update(int id, Bestellijn lijn)
    {
        Bestellijn? bestaand = GetById(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.Omschrijving = lijn.Omschrijving;
        bestaand.Aantal = lijn.Aantal;
        bestaand.StukPrijs = lijn.StukPrijs;
        bestaand.IsActief = lijn.IsActief;
    }
}
