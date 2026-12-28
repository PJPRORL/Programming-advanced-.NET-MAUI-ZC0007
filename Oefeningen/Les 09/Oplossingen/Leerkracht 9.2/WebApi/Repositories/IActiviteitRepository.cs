using WebApi.Models;

namespace WebApi.Repositories;

public interface IActiviteitRepository
{
    Activiteit? GetById(int id);
    Activiteit Create(Activiteit activiteit);
}
