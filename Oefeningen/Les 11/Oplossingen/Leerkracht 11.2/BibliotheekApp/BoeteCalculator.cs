namespace BibliotheekApp;

public class BoeteCalculator
{
    private const decimal TariefGewoon = 0.50m;
    private const decimal TariefNaslagwerk = 1.25m;
    private const decimal MaximumBoete = 20.00m;

    public decimal BerekenBoete(int dagenTeLaat, bool isNaslagwerk)
    {
        if (dagenTeLaat < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dagenTeLaat), "Het aantal dagen mag niet negatief zijn.");
        }

        decimal tarief = isNaslagwerk ? TariefNaslagwerk : TariefGewoon;

        return Math.Min(dagenTeLaat * tarief, MaximumBoete);
    }
}
