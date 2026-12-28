using System.Text.Json;
using WebApi.Models;

namespace WebApi.Repositories;

public class BestandBestellijnRepository : IBestellijnRepository
{
    private const string Bestandsnaam = "bestellijnen.json";

    private static readonly JsonSerializerOptions _opties = new JsonSerializerOptions { WriteIndented = true };

    private readonly List<Bestellijn> _lijnen;

    public BestandBestellijnRepository()
    {
        if (File.Exists(Bestandsnaam))
        {
            string json = File.ReadAllText(Bestandsnaam);
            _lijnen = JsonSerializer.Deserialize<List<Bestellijn>>(json) ?? new List<Bestellijn>();
        }
        else
        {
            _lijnen = Startlijst.Maak();
            Bewaar();
        }
    }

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
        Bewaar();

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

        Bewaar();
    }

    private void Bewaar()
    {
        File.WriteAllText(Bestandsnaam, JsonSerializer.Serialize(_lijnen, _opties));
    }
}
