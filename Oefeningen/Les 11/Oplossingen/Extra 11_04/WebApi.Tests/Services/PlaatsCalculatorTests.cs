using NUnit.Framework;
using WebApi.Services;

namespace WebApi.Tests.Services;

public class PlaatsCalculatorTests
{
    private PlaatsCalculator _calculator = null!;

    [SetUp]
    public void SetUp()
    {
        _calculator = new PlaatsCalculator();
    }

    [TestCase(6, 2, 4)]
    [TestCase(4, 4, 0)]
    [TestCase(2, 3, 0)]
    [TestCase(5, 0, 5)]
    public void BerekenVrijePlaatsen_GeldigeInvoer_GeeftVrijePlaatsen(int capaciteit, int aantalDieren, int verwacht)
    {
        int resultaat = _calculator.BerekenVrijePlaatsen(capaciteit, aantalDieren);

        Assert.That(resultaat, Is.EqualTo(verwacht));
    }

    [Test]
    public void BerekenVrijePlaatsen_NegatieveCapaciteit_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenVrijePlaatsen(-1, 3));
    }

    [Test]
    public void BerekenVrijePlaatsen_NegatiefAantalDieren_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenVrijePlaatsen(5, -1));
    }
}
