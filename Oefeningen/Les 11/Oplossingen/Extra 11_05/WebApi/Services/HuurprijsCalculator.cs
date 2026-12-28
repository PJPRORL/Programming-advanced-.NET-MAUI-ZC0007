namespace WebApi.Services;

public class HuurprijsCalculator
{
    private const int KortingVanaf = 7;
    private const decimal Korting = 0.15m;
    private const decimal MaximumKorting = 20.00m;

    public decimal BerekenPrijs(decimal prijsPerDag, int aantalDagen)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(prijsPerDag);
        ArgumentOutOfRangeException.ThrowIfNegative(aantalDagen);

        decimal totaal = prijsPerDag * aantalDagen;

        if (aantalDagen < KortingVanaf)
        {
            return totaal;
        }

        return totaal - Math.Min(totaal * Korting, MaximumKorting);
    }
}
