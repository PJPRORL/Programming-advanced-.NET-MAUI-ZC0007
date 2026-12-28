using WebApi.Data;
using WebApi.Repositories;

namespace WebApi.Services;

public class PlaatsService : IPlaatsService
{
    private readonly IUnitOfWork _uow;

    public PlaatsService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<PlaatsResultaat> BeoordeelAsync(int concertId, int zaalcapaciteit, int aantalGevraagd)
    {
        // 1. klopt de vraag? Zo niet, dan vragen we niets aan de database
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(concertId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(zaalcapaciteit);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(aantalGevraagd);

        int verkocht = await _uow.ConcertRepository.AantalVerkochteTicketsAsync(concertId);

        // 2. klopt het antwoord?
        if (verkocht < 0 || verkocht > zaalcapaciteit)
        {
            throw new InvalidOperationException($"Het aantal verkochte tickets ({verkocht}) kan niet kloppen.");
        }

        // 3. past het?
        int vrij = zaalcapaciteit - verkocht;

        if (aantalGevraagd > vrij)
        {
            return new PlaatsResultaat { Goedgekeurd = false, AantalToegekend = 0, ResterendNa = vrij };
        }

        return new PlaatsResultaat { Goedgekeurd = true, AantalToegekend = aantalGevraagd, ResterendNa = vrij - aantalGevraagd };
    }
}
