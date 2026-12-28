using WebApi.Models;

namespace WebApi.Repositories;

public class ReserveringRepository : IReserveringRepository
{
    private readonly List<Reservering> _reserveringen = new List<Reservering>();
    private int _volgendeId = 1;

    public Reservering? GetById(int id)
    {
        return _reserveringen.FirstOrDefault(x => x.Id == id);
    }

    public Reservering Create(Reservering nieuw)
    {
        nieuw.Id = _volgendeId++;
        _reserveringen.Add(nieuw);

        return nieuw;
    }

    public bool WordtGebruikt(int apparaatId)
    {
        return _reserveringen.Any(x => x.ApparaatId == apparaatId);
    }
}
