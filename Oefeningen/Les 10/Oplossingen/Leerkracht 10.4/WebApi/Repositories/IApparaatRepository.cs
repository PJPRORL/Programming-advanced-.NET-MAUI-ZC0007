using WebApi.Models;

namespace WebApi.Repositories;

public interface IApparaatRepository
{
    Apparaat? GetById(int id);
}
