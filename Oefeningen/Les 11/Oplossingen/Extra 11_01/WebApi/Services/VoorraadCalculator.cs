namespace WebApi.Services;

public class VoorraadCalculator
{
    public decimal BerekenVoorraadwaarde(decimal prijs, int aantalOpVoorraad)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(prijs);
        ArgumentOutOfRangeException.ThrowIfNegative(aantalOpVoorraad);
        return prijs * aantalOpVoorraad;
    }
}
