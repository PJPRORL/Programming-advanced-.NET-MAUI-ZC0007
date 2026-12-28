using NUnit.Framework;

namespace BibliotheekApp.Tests;

public class BoeteCalculatorTests
{
    private BoeteCalculator _calculator = null!;

    [SetUp]
    public void SetUp()
    {
        _calculator = new BoeteCalculator();
    }

    [TestCase(0, false, 0.00)]
    [TestCase(3, false, 1.50)]
    [TestCase(3, true, 3.75)]
    public void BerekenBoete_OnderHetMaximum_GeeftDagenMaalTarief(int dagen, bool isNaslagwerk, decimal verwacht)
    {
        decimal boete = _calculator.BerekenBoete(dagen, isNaslagwerk);

        Assert.That(boete, Is.EqualTo(verwacht));
    }

    [TestCase(40, false)]
    [TestCase(50, false)]
    [TestCase(16, true)]
    [TestCase(50, true)]
    public void BerekenBoete_VanafHetMaximum_GeeftTwintigEuro(int dagen, bool isNaslagwerk)
    {
        decimal boete = _calculator.BerekenBoete(dagen, isNaslagwerk);

        Assert.That(boete, Is.EqualTo(20.00m));
    }

    [Test]
    public void BerekenBoete_NegatiefAantalDagen_GooitException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.BerekenBoete(-1, false));
    }
}
