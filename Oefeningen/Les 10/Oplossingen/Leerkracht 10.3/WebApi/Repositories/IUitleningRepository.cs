using WebApi.Models;

namespace WebApi.Repositories;

public interface IUitleningRepository
{
    Uitlening? GetById(int id);
    Uitlening Create(Uitlening nieuw);
}
