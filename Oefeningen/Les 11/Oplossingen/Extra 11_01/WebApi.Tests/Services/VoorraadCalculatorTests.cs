using NUnit.Framework;
using WebApi.Services;

namespace WebApi.Tests.Services;

public class VoorraadCalculatorTests
{
    private VoorraadCalculator _calculator = null!;

    [SetUp]
    public void SetUp()
    {
        _calculator = new VoorraadCalculator();
    }

    [TestCase(389.00, 0, 0.00)]
    [TestCase(229.50, 3, 688.50)]
    [TestCase(12.50, 4, 50.00)]
    [TestCase(0.00, 5, 0.00)]
    public void BerekenVoorraadwaarde_GeldigeInvoer_GeeftPrijsMaalAantal(decimal prijs, int aantal, decimal verwacht)
    {
        decimal resultaat = _calculator.BerekenVoorraadwaarde(prijs, aantal);

        Assert.That(resultaat, Is.EqualTo(verwacht));
    }

    [Test]
    public void BerekenVoorraadwaarde_NegatievePrijs_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenVoorraadwaarde(-1m, 3));
    }

    [Test]
    public void BerekenVoorraadwaarde_NegatieveVoorraad_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenVoorraadwaarde(12.50m, -1));
    }
}
