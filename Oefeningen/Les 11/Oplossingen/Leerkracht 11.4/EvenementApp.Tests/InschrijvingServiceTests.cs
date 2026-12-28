using Moq;
using NUnit.Framework;

namespace EvenementApp.Tests;

public class InschrijvingServiceTests
{
    private Mock<IInschrijvingRepository> _repositoryMock = null!;
    private InschrijvingService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _repositoryMock = new Mock<IInschrijvingRepository>();
        _service = new InschrijvingService(_repositoryMock.Object);
    }

    [TestCase(0, 20, 2, false, 60.00)]
    [TestCase(5, 20, 3, true, 81.00)]
    [TestCase(18, 20, 2, false, 60.00)]
    public void Beoordeel_ErIsPlaats_KeurtGoed(int huidig, int capaciteit, int gevraagd, bool korting, decimal verwachteprijs)
    {
        // Arrange
        _repositoryMock.Setup(r => r.AantalInschrijvingenVoorEvenement(1)).Returns(huidig);

        // Act
        InschrijvingResultaat resultaat = _service.Beoordeel(1, capaciteit, gevraagd, korting);

        // Assert
        Assert.That(resultaat.Goedgekeurd, Is.True);
        Assert.That(resultaat.AantalToegekend, Is.EqualTo(gevraagd));
        Assert.That(resultaat.TotaalPrijs, Is.EqualTo(verwachteprijs));
    }

    [TestCase(18, 20, 3, false)]
    [TestCase(20, 20, 1, true)]
    public void Beoordeel_TeWeinigPlaats_WijstAf(int huidig, int capaciteit, int gevraagd, bool korting)
    {
        _repositoryMock.Setup(r => r.AantalInschrijvingenVoorEvenement(1)).Returns(huidig);

        InschrijvingResultaat resultaat = _service.Beoordeel(1, capaciteit, gevraagd, korting);

        Assert.That(resultaat.Goedgekeurd, Is.False);
        Assert.That(resultaat.AantalToegekend, Is.Zero);
        Assert.That(resultaat.TotaalPrijs, Is.Zero);
    }

    [TestCase(0, 20, 2)]
    [TestCase(1, 0, 2)]
    [TestCase(1, 20, 0)]
    [TestCase(1, 20, -3)]
    public void Beoordeel_OngeldigeInvoer_GooitExceptionEnVraagtNiets(int evenementId, int capaciteit, int gevraagd)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _service.Beoordeel(evenementId, capaciteit, gevraagd, false));

        _repositoryMock.Verify(r => r.AantalInschrijvingenVoorEvenement(It.IsAny<int>()), Times.Never);
    }

    [TestCase(-1)]
    [TestCase(21)]
    public void Beoordeel_OnmogelijkAantalUitDeRepository_GooitException(int huidig)
    {
        _repositoryMock.Setup(r => r.AantalInschrijvingenVoorEvenement(1)).Returns(huidig);

        Assert.Throws<InvalidOperationException>(() => _service.Beoordeel(1, 20, 1, false));
    }

    [TestCase(0)]
    [TestCase(20)]
    public void Beoordeel_GeldigeAanvraag_VraagtPreciesEenKeer(int huidig)
    {
        _repositoryMock.Setup(r => r.AantalInschrijvingenVoorEvenement(8)).Returns(huidig);

        _service.Beoordeel(8, 20, 1, false);

        // goedgekeurd of afgewezen: allebei één oproep, met het juiste nummer
        _repositoryMock.Verify(r => r.AantalInschrijvingenVoorEvenement(8), Times.Once);
    }
}
