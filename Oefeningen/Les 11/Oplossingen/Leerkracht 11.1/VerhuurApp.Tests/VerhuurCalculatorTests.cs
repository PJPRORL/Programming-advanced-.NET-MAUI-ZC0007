using NUnit.Framework;

namespace VerhuurApp.Tests;

public class VerhuurCalculatorTests
{
    private VerhuurCalculator _calculator = null!;

    [SetUp]
    public void SetUp()
    {
        // vóór elke test opnieuw
        _calculator = new VerhuurCalculator();
    }

    [TestCase(12.50, 1, 12.50)]
    [TestCase(12.50, 4, 50.00)]
    [TestCase(0.00, 3, 0.00)]
    [TestCase(12.50, 0, 0.00)]
    public void BerekenPrijs_GeldigeInvoer_GeeftDagprijsMaalDagen(decimal dagprijs, int aantalDagen, decimal verwacht)
    {
        // Act
        decimal resultaat = _calculator.BerekenPrijs(dagprijs, aantalDagen);

        // Assert
        Assert.That(resultaat, Is.EqualTo(verwacht));
    }

    [Test]
    public void BerekenPrijs_NegatieveDagprijs_GooitException()
    {
        // () => : we geven de oproep mee, en NUnit voert ze uit
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenPrijs(-1m, 3));
    }

    [Test]
    public void BerekenPrijs_NegatiefAantalDagen_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenPrijs(12.50m, -1));
    }
}
