using WebApi.Models;

namespace WebApi.Repositories;

public class UitleningRepository : IUitleningRepository
{
    private readonly List<Uitlening> _uitleningen = new List<Uitlening>();
    private int _volgendeId = 1;

    public Uitlening? GetById(int id)
    {
        return _uitleningen.FirstOrDefault(x => x.Id == id);
    }

    public Uitlening Create(Uitlening nieuw)
    {
        nieuw.Id = _volgendeId++;
        _uitleningen.Add(nieuw);

        return nieuw;
    }
}
