using WebApi.Models;

namespace WebApi.Repositories;

public interface ITicketRepository
{
    List<Ticket> GetAll();
    List<Ticket> GetGeldig();
    Ticket? GetById(int id);
    Ticket Create(Ticket ticket);
    void Update(int id, Ticket ticket);
}
