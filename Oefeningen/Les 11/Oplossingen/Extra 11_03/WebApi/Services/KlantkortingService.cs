using WebApi.Data;
using WebApi.Repositories;

namespace WebApi.Services;

public class KlantkortingService : IKlantkortingService
{
    private const decimal MaximumKorting = 100.00m;

    private readonly IUnitOfWork _uow;

    public KlantkortingService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<KortingResultaat> BerekenAsync(string klantnaam, decimal bedrag)
    {
        // 1. klopt de vraag? Zo niet, dan vragen we niets aan de database
        if (string.IsNullOrWhiteSpace(klantnaam))
        {
            throw new ArgumentException("De klantnaam is verplicht.", nameof(klantnaam));
        }

        ArgumentOutOfRangeException.ThrowIfNegative(bedrag);

        int aantal = await _uow.BestellingRepository.AantalBestellingenVanKlantAsync(klantnaam);

        // 2. klopt het antwoord?
        if (aantal < 0)
        {
            throw new InvalidOperationException($"Een klant kan geen {aantal} bestellingen hebben.");
        }

        // 3. de regels
        int percentage = 0;

        if (aantal >= 3)
        {
            percentage += 5;
        }

        if (bedrag >= 1000)
        {
            percentage += 2;
        }

        decimal korting = Math.Min(bedrag * percentage / 100, MaximumKorting);

        return new KortingResultaat
        {
            Kortingspercentage = percentage,
            Korting = korting,
            TeBetalen = bedrag - korting
        };
    }
}
