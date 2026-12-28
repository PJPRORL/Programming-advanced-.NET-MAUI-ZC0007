using NUnit.Framework;
using WebApi.Services;

namespace WebApi.Tests.Services;

public class BundelprijsCalculatorTests
{
    private BundelprijsCalculator _calculator = null!;

    [SetUp]
    public void SetUp()
    {
        _calculator = new BundelprijsCalculator();
    }

    [TestCase(29.90, 1, 29.90)]
    [TestCase(29.90, 3, 89.70)]
    [TestCase(24.90, 0, 0.00)]
    public void BerekenPrijs_MinderDanVierStuks_GeenKorting(decimal stukprijs, int aantal, decimal verwacht)
    {
        decimal resultaat = _calculator.BerekenPrijs(stukprijs, aantal);

        Assert.That(resultaat, Is.EqualTo(verwacht));
    }

    [TestCase(29.90, 4, 107.64)]
    public void BerekenPrijs_VanafVierStuks_TienProcentKorting(decimal stukprijs, int aantal, decimal verwacht)
    {
        decimal resultaat = _calculator.BerekenPrijs(stukprijs, aantal);

        Assert.That(resultaat, Is.EqualTo(verwacht));
    }

    [TestCase(24.90, 10, 234.00)]
    public void BerekenPrijs_GroteBestelling_KortingIsHoogstensVijftienEuro(decimal stukprijs, int aantal, decimal verwacht)
    {
        decimal resultaat = _calculator.BerekenPrijs(stukprijs, aantal);

        Assert.That(resultaat, Is.EqualTo(verwacht));
    }

    [Test]
    public void BerekenPrijs_NegatieveStukprijs_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenPrijs(-1m, 3));
    }

    [Test]
    public void BerekenPrijs_NegatiefAantal_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenPrijs(29.90m, -1));
    }
}
