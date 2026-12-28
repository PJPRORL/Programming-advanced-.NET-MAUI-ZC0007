namespace VerhuurApp;

public class VerhuurCalculator
{
    public decimal BerekenPrijs(decimal dagprijs, int aantalDagen)
    {
        if (dagprijs < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dagprijs), "De dagprijs mag niet negatief zijn.");
        }

        if (aantalDagen < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(aantalDagen), "Het aantal dagen mag niet negatief zijn.");
        }

        return dagprijs * aantalDagen;
    }
}
