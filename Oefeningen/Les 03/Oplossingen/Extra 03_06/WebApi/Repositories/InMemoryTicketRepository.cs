using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryTicketRepository : ITicketRepository
{
    private readonly List<Ticket> _tickets = Startlijst.Maak();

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
    }
}
