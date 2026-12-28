namespace WebApi.Services;

public class BundelprijsCalculator
{
    private const int KortingVanaf = 4;
    private const decimal Korting = 0.10m;
    private const decimal MaximumKorting = 15.00m;

    public decimal BerekenPrijs(decimal stukprijs, int aantal)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(stukprijs);
        ArgumentOutOfRangeException.ThrowIfNegative(aantal);

        decimal totaal = stukprijs * aantal;

        if (aantal < KortingVanaf)
        {
            return totaal;
        }

        return totaal - Math.Min(totaal * Korting, MaximumKorting);
    }
}
