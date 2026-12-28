using WebApi.Models;

namespace WebApi.Repositories;

public class TrainingsgroepRepository : ITrainingsgroepRepository
{
    private readonly List<Trainingsgroep> _groepen = new List<Trainingsgroep>
    {
        new Trainingsgroep { Id = 1, Naam = "Junioren", Dag = "maandag", MaximumLeden = 20, Actief = true }
    };

    public Trainingsgroep? GetById(int id)
    {
        return _groepen.FirstOrDefault(g => g.Id == id);
    }
}
