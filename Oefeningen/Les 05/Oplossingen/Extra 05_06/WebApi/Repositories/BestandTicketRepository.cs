using System.Text.Json;
using WebApi.Models;

namespace WebApi.Repositories;

public class BestandTicketRepository : ITicketRepository
{
    private const string Bestandsnaam = "tickets.json";

    private static readonly JsonSerializerOptions _opties = new JsonSerializerOptions { WriteIndented = true };

    // elke methode leest het bestand, en schrijft het terug als er iets veranderde
    private async Task<List<Ticket>> LeesAsync()
    {
        if (!File.Exists(Bestandsnaam))
        {
            await BewaarAsync(Startlijst.Maak());
        }

        string json = await File.ReadAllTextAsync(Bestandsnaam);

        return JsonSerializer.Deserialize<List<Ticket>>(json) ?? new List<Ticket>();
    }

    private async Task BewaarAsync(List<Ticket> lijst)
    {
        await File.WriteAllTextAsync(Bestandsnaam, JsonSerializer.Serialize(lijst, _opties));
    }

    public async Task<List<Ticket>> GetGeldigeAsync()
    {
        return (await LeesAsync()).Where(t => !t.IsGeannuleerd).OrderBy(t => t.Id).ToList();
    }

    public async Task<List<Ticket>> GetAllesAsync()
    {
        return (await LeesAsync()).OrderBy(t => t.Id).ToList();
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return (await LeesAsync()).FirstOrDefault(t => t.Id == id);
    }

    public async Task<Ticket> CreateAsync(Ticket ticket)
    {
        List<Ticket> lijst = await LeesAsync();

        ticket.Id = lijst.Count == 0 ? 1 : lijst.Max(t => t.Id) + 1;
        ticket.IsGeannuleerd = false;

        lijst.Add(ticket);
        await BewaarAsync(lijst);

        return ticket;
    }

    public async Task UpdateAsync(int id, Ticket ticket)
    {
        await PasAanAsync(id, t =>
        {
            t.Naam = ticket.Naam;
            t.Rij = ticket.Rij;
            t.Stoel = ticket.Stoel;
            t.Prijs = ticket.Prijs;
        });
    }

    public async Task AnnuleerAsync(int id)
    {
        await PasAanAsync(id, t => t.IsGeannuleerd = true);
    }

    public async Task HerstelAsync(int id)
    {
        await PasAanAsync(id, t => t.IsGeannuleerd = false);
    }

    public async Task VerhuisAsync(int id, int rij, int stoel)
    {
        await PasAanAsync(id, t =>
        {
            t.Rij = rij;
            t.Stoel = stoel;
        });
    }

    // lezen, zoeken, aanpassen, bewaren: één keer geschreven
    private async Task PasAanAsync(int id, Action<Ticket> wijziging)
    {
        List<Ticket> lijst = await LeesAsync();
        Ticket? bestaand = lijst.FirstOrDefault(t => t.Id == id);

        if (bestaand == null)
        {
            return;
        }

        wijziging(bestaand);
        await BewaarAsync(lijst);
    }

    public async Task<bool> IsPlaatsBezetAsync(int rij, int stoel, int behalveId)
    {
        return (await GetGeldigeAsync()).Any(t => t.Rij == rij && t.Stoel == stoel && t.Id != behalveId);
    }

    public async Task<double> GetOpbrengstAsync()
    {
        return Math.Round((await GetGeldigeAsync()).Sum(t => t.Prijs), 2);
    }

    public async Task<List<Ticket>> GetByRijAsync(int rij)
    {
        return (await GetGeldigeAsync()).Where(t => t.Rij == rij).OrderBy(t => t.Stoel).ToList();
    }

    public async Task<int> CountByRijAsync(int rij)
    {
        return (await GetGeldigeAsync()).Count(t => t.Rij == rij);
    }

    public async Task<double> GetGemiddeldePrijsAsync()
    {
        List<Ticket> geldig = await GetGeldigeAsync();

        return geldig.Count == 0 ? 0 : geldig.Average(t => t.Prijs);
    }

    public async Task<List<Ticket>> GetSortedByPrijsAsync(bool descending)
    {
        List<Ticket> geldig = await GetGeldigeAsync();

        return descending
            ? geldig.OrderByDescending(t => t.Prijs).ThenBy(t => t.Id).ToList()
            : geldig.OrderBy(t => t.Prijs).ThenBy(t => t.Id).ToList();
    }
}
