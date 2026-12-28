using WebApi.Models;

namespace WebApi.Repositories;

public interface IMateriaalRepository
{
    Materiaal? GetById(int id);
}
