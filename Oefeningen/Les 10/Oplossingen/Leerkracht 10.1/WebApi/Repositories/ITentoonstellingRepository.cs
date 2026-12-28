using WebApi.Models;

namespace WebApi.Repositories;

public interface ITentoonstellingRepository
{
    Tentoonstelling? GetById(int id);
    Tentoonstelling Create(Tentoonstelling nieuw);
}
