using WebApi.Models;

namespace WebApi.Repositories;

public interface IVentilatorRepository
{
    List<Ventilator> GetAll();
    Ventilator? GetById(int id);
    Ventilator Create(Ventilator ventilator);
    void Update(int id, Ventilator ventilator);
    void Delete(int id);
}
