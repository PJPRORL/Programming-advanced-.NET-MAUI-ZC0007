namespace WebApi.Services;

public class PlaatsCalculator
{
    public int BerekenVrijePlaatsen(int capaciteit, int aantalDieren)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capaciteit);
        ArgumentOutOfRangeException.ThrowIfNegative(aantalDieren);
        return Math.Max(0, capaciteit - aantalDieren);
    }
}
