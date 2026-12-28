using WebApi.Models;

namespace WebApi.Repositories;

public interface IReserveringRepository
{
    Reservering? GetById(int id);
    Reservering Create(Reservering nieuw);
    bool WordtGebruikt(int apparaatId);
}
