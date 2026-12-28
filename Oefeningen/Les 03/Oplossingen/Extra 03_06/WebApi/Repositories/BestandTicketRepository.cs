using System.Text.Json;
using WebApi.Models;

namespace WebApi.Repositories;

public class BestandTicketRepository : ITicketRepository
{
    private const string Bestandsnaam = "tickets.json";

    private static readonly JsonSerializerOptions _opties = new JsonSerializerOptions { WriteIndented = true };

    private readonly List<Ticket> _tickets;

    public BestandTicketRepository()
    {
        if (File.Exists(Bestandsnaam))
        {
            string json = File.ReadAllText(Bestandsnaam);
            _tickets = JsonSerializer.Deserialize<List<Ticket>>(json) ?? new List<Ticket>();
        }
        else
        {
            _tickets = Startlijst.Maak();
            Bewaar();
        }
    }

    public List<Ticket> GetAll()
    {
        return _tickets;
    }

    public List<Ticket> GetGeldig()
    {
        return _tickets.Where(x => !x.IsGeannuleerd).ToList();
    }

    public Ticket? GetById(int id)
    {
        return _tickets.FirstOrDefault(x => x.Id == id);
    }

    public Ticket Create(Ticket ticket)
    {
        ticket.Id = _tickets.Count == 0 ? 1 : _tickets.Max(x => x.Id) + 1;
        _tickets.Add(ticket);
        Bewaar();

        return ticket;
    }

    public void Update(int id, Ticket ticket)
    {
        Ticket? bestaand = GetById(id);

        if (bestaand == null)
        {
            return;
        }

        bestaand.Naam = ticket.Naam;
        bestaand.Rij = ticket.Rij;
        bestaand.Stoel = ticket.Stoel;
        bestaand.Prijs = ticket.Prijs;
        bestaand.IsGeannuleerd = ticket.IsGeannuleerd;

        Bewaar();
    }

    private void Bewaar()
    {
        File.WriteAllText(Bestandsnaam, JsonSerializer.Serialize(_tickets, _opties));
    }
}
