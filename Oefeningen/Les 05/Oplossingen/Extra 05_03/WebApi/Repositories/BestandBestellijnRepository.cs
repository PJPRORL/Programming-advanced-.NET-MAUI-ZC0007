using System.Text.Json;
using WebApi.Models;

namespace WebApi.Repositories;

public class BestandBestellijnRepository : IBestellijnRepository
{
    private const string Bestandsnaam = "bestellijnen.json";

    private static readonly JsonSerializerOptions _opties = new JsonSerializerOptions { WriteIndented = true };

    // elke methode leest het bestand, en schrijft het terug als er iets veranderde
    private async Task<List<Bestellijn>> LeesAsync()
    {
        if (!File.Exists(Bestandsnaam))
        {
            await BewaarAsync(Startlijst.Maak());
        }

        string json = await File.ReadAllTextAsync(Bestandsnaam);

        return JsonSerializer.Deserialize<List<Bestellijn>>(json) ?? new List<Bestellijn>();
    }

    private async Task BewaarAsync(List<Bestellijn> lijst)
    {
        await File.WriteAllTextAsync(Bestandsnaam, JsonSerializer.Serialize(lijst, _opties));
    }

    public async Task<List<Bestellijn>> GetActieveAsync()
    {
        return (await LeesAsync()).Where(b => b.IsActief).OrderBy(b => b.Id).ToList();
    }

    public async Task<List<Bestellijn>> GetAllesAsync()
    {
        return (await LeesAsync()).OrderBy(b => b.Id).ToList();
    }

    public async Task<Bestellijn?> GetByIdAsync(int id)
    {
        return (await LeesAsync()).FirstOrDefault(b => b.Id == id);
    }

    public async Task<Bestellijn> CreateAsync(Bestellijn bestellijn)
    {
        List<Bestellijn> lijst = await LeesAsync();

        bestellijn.Id = lijst.Count == 0 ? 1 : lijst.Max(b => b.Id) + 1;
        bestellijn.IsActief = true;

        lijst.Add(bestellijn);
        await BewaarAsync(lijst);

        return bestellijn;
    }

    public async Task UpdateAsync(int id, Bestellijn bestellijn)
    {
        List<Bestellijn> lijst = await LeesAsync();
        Bestellijn? bestaand = lijst.FirstOrDefault(b => b.Id == id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.Omschrijving = bestellijn.Omschrijving;
        bestaand.Aantal = bestellijn.Aantal;
        bestaand.StukPrijs = bestellijn.StukPrijs;

        await BewaarAsync(lijst);
    }

    public async Task SchrapAsync(int id)
    {
        await ZetActiefAsync(b => b.Id == id, false);
    }

    public async Task HerstelAsync(int id)
    {
        await ZetActiefAsync(b => b.Id == id, true);
    }

    public async Task SchrapAllesAsync()
    {
        await ZetActiefAsync(b => true, false);
    }

    private async Task ZetActiefAsync(Func<Bestellijn, bool> welke, bool isActief)
    {
        List<Bestellijn> lijst = await LeesAsync();

        foreach (Bestellijn lijn in lijst.Where(welke))
        {
            lijn.IsActief = isActief;
        }

        await BewaarAsync(lijst);
    }

    public async Task<double> GetTotaalActiefAsync()
    {
        return Totaal(await GetActieveAsync());
    }

    public async Task<BestelFiche> GetFicheAsync()
    {
        List<Bestellijn> lijst = await LeesAsync();
        List<Bestellijn> actief = lijst.Where(b => b.IsActief).ToList();
        List<Bestellijn> geschrapt = lijst.Where(b => !b.IsActief).ToList();

        return new BestelFiche
        {
            AantalActieveLijnen = actief.Count,
            AantalGeschrapteLijnen = geschrapt.Count,
            TotaalActief = Totaal(actief),
            TotaalGeschrapt = Totaal(geschrapt),
            DuursteActieveLijn = actief.OrderByDescending(b => b.Aantal * b.StukPrijs).FirstOrDefault(),
            IsLeeg = actief.Count == 0
        };
    }

    private static double Totaal(List<Bestellijn> lijnen)
    {
        return Math.Round(lijnen.Sum(b => b.Aantal * b.StukPrijs), 2);
    }

    public async Task<List<Bestellijn>> GetBovenAsync(double bedrag)
    {
        return (await GetActieveAsync()).Where(b => b.Aantal * b.StukPrijs > bedrag).ToList();
    }

    public async Task<double> GetGemiddeldeLijnwaardeAsync()
    {
        List<Bestellijn> actief = await GetActieveAsync();

        return actief.Count == 0 ? 0 : actief.Average(b => b.Aantal * b.StukPrijs);
    }

    public async Task<bool> HasAnyActiefAsync()
    {
        return (await LeesAsync()).Any(b => b.IsActief);
    }
}
