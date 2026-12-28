using WebApi.Models;

namespace WebApi.Repositories;

public class ActiviteitRepository : IActiviteitRepository
{
    private readonly List<Activiteit> _activiteiten = new List<Activiteit>();
    private int _volgendeId = 1;

    public Activiteit? GetById(int id)
    {
        return _activiteiten.FirstOrDefault(a => a.Id == id);
    }

    public Activiteit Create(Activiteit activiteit)
    {
        activiteit.Id = _volgendeId++;
        _activiteiten.Add(activiteit);

        return activiteit;
    }
}
