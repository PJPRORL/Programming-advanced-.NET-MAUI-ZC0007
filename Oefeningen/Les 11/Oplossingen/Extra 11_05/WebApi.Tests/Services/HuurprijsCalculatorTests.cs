using NUnit.Framework;
using WebApi.Services;

namespace WebApi.Tests.Services;

public class HuurprijsCalculatorTests
{
    private HuurprijsCalculator _calculator = null!;

    [SetUp]
    public void SetUp()
    {
        _calculator = new HuurprijsCalculator();
    }

    [TestCase(12.50, 1, 12.50)]
    [TestCase(12.50, 6, 75.00)]
    [TestCase(18.00, 0, 0.00)]
    public void BerekenPrijs_MinderDanZevenDagen_GeenKorting(decimal prijsPerDag, int aantalDagen, decimal verwacht)
    {
        decimal resultaat = _calculator.BerekenPrijs(prijsPerDag, aantalDagen);

        Assert.That(resultaat, Is.EqualTo(verwacht));
    }

    [TestCase(12.50, 7, 74.375)]
    public void BerekenPrijs_VanafZevenDagen_VijftienProcentKorting(decimal prijsPerDag, int aantalDagen, decimal verwacht)
    {
        decimal resultaat = _calculator.BerekenPrijs(prijsPerDag, aantalDagen);

        Assert.That(resultaat, Is.EqualTo(verwacht));
    }

    [TestCase(30.00, 10, 280.00)]
    public void BerekenPrijs_LangeHuur_KortingIsHoogstensTwintigEuro(decimal prijsPerDag, int aantalDagen, decimal verwacht)
    {
        decimal resultaat = _calculator.BerekenPrijs(prijsPerDag, aantalDagen);

        Assert.That(resultaat, Is.EqualTo(verwacht));
    }

    [Test]
    public void BerekenPrijs_NegatievePrijs_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenPrijs(-1m, 3));
    }

    [Test]
    public void BerekenPrijs_NegatiefAantalDagen_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenPrijs(12.50m, -1));
    }
}
