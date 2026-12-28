namespace EvenementApp;

public class InschrijvingService
{
    private const decimal PrijsPerPersoon = 30m;
    private const decimal Korting = 0.10m;

    private readonly IInschrijvingRepository _inschrijvingRepository;

    public InschrijvingService(IInschrijvingRepository inschrijvingRepository)
    {
        _inschrijvingRepository = inschrijvingRepository;
    }

    public InschrijvingResultaat Beoordeel(int evenementId, int capaciteit, int aangevraagdAantal, bool heeftKortingscode)
    {
        // 1. klopt de vraag? Zo niet, dan vragen we niets aan de repository
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(evenementId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capaciteit);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(aangevraagdAantal);

        int huidigAantal = _inschrijvingRepository.AantalInschrijvingenVoorEvenement(evenementId);

        // 2. klopt het antwoord van de repository?
        if (huidigAantal < 0 || huidigAantal > capaciteit)
        {
            throw new InvalidOperationException($"Het aantal inschrijvingen ({huidigAantal}) kan niet kloppen.");
        }

        // 3. past het?
        if (huidigAantal + aangevraagdAantal > capaciteit)
        {
            return new InschrijvingResultaat { Goedgekeurd = false, AantalToegekend = 0, TotaalPrijs = 0m };
        }

        decimal totaal = aangevraagdAantal * PrijsPerPersoon;

        if (heeftKortingscode)
        {
            totaal -= totaal * Korting;
        }

        return new InschrijvingResultaat { Goedgekeurd = true, AantalToegekend = aangevraagdAantal, TotaalPrijs = totaal };
    }
}
