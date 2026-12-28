using WebApi.Models;

namespace WebApi.Repositories;

public interface ITrainingsgroepRepository
{
    Trainingsgroep? GetById(int id);
}
