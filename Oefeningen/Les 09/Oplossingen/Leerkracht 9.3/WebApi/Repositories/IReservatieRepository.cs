using WebApi.Models;

namespace WebApi.Repositories;

public interface IReservatieRepository
{
    Reservatie? GetById(int id);
}
