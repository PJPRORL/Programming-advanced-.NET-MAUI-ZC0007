using WebApi.Models;

namespace WebApi.Repositories;

public class InMemoryVerhuringRepository : IVerhuringRepository
{
    private readonly List<Verhuring> _verhuringen = new List<Verhuring>();

    public void Create(Verhuring verhuring)
    {
        // de lijst begint leeg: Max() zou dan een fout geven
        verhuring.Id = _verhuringen.Count == 0 ? 1 : _verhuringen.Max(x => x.Id) + 1;
        _verhuringen.Add(verhuring);
    }

    public List<Verhuring> GetAll()
    {
        return _verhuringen;
    }
}
