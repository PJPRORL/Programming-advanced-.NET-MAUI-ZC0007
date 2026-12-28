using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryWijzigingRepository : IWijzigingRepository
{
    private readonly List<Wijziging> _wijzigingen = new List<Wijziging>();

    public void Create(Wijziging wijziging)
    {
        // de lijst begint leeg: Max() zou dan een fout geven
        wijziging.Id = _wijzigingen.Count == 0 ? 1 : _wijzigingen.Max(x => x.Id) + 1;
        _wijzigingen.Add(wijziging);
    }

    public List<Wijziging> GetAll()
    {
        return _wijzigingen;
    }
}
