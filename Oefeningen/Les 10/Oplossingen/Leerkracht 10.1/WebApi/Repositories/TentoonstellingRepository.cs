using WebApi.Models;

namespace WebApi.Repositories;

public class TentoonstellingRepository : ITentoonstellingRepository
{
    private readonly List<Tentoonstelling> _tentoonstellingen = new List<Tentoonstelling>();
    private int _volgendeId = 1;

    public Tentoonstelling? GetById(int id)
    {
        return _tentoonstellingen.FirstOrDefault(x => x.Id == id);
    }

    public Tentoonstelling Create(Tentoonstelling nieuw)
    {
        nieuw.Id = _volgendeId++;
        _tentoonstellingen.Add(nieuw);

        return nieuw;
    }
}
