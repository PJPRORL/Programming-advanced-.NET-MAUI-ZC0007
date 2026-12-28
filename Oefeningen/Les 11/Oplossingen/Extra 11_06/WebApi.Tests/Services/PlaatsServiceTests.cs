using Moq;
using NUnit.Framework;
using WebApi.Data;
using WebApi.Repositories;
using WebApi.Services;

namespace WebApi.Tests.Services;

public class PlaatsServiceTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IConcertRepository> _repositoryMock = null!;
    private PlaatsService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _repositoryMock = new Mock<IConcertRepository>();
        _uowMock.Setup(u => u.ConcertRepository).Returns(_repositoryMock.Object);

        _service = new PlaatsService(_uowMock.Object);
    }

    [TestCase(0, 2, true, 2, 598)]
    [TestCase(595, 5, true, 5, 0)]
    [TestCase(598, 3, false, 0, 2)]
    [TestCase(600, 1, false, 0, 0)]
    public async Task Beoordeel_GeldigeVraag_GeeftHetJuisteResultaat(int verkocht, int gevraagd, bool goedgekeurd, int toegekend, int resterend)
    {
        // Arrange
        _repositoryMock.Setup(r => r.AantalVerkochteTicketsAsync(2)).ReturnsAsync(verkocht);

        // Act
        PlaatsResultaat resultaat = await _service.BeoordeelAsync(2, 600, gevraagd);

        // Assert
        Assert.That(resultaat.Goedgekeurd, Is.EqualTo(goedgekeurd));
        Assert.That(resultaat.AantalToegekend, Is.EqualTo(toegekend));
        Assert.That(resultaat.ResterendNa, Is.EqualTo(resterend));
    }

    [Test]
    public void Beoordeel_NulPlaatsenGevraagd_GooitExceptionEnVraagtNiets()
    {
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.BeoordeelAsync(2, 600, 0));

        _repositoryMock.Verify(r => r.AantalVerkochteTicketsAsync(It.IsAny<int>()), Times.Never);
    }

    [Test]
    public void Beoordeel_MeerVerkochtDanPlaatsen_GooitException()
    {
        _repositoryMock.Setup(r => r.AantalVerkochteTicketsAsync(2)).ReturnsAsync(601);

        Assert.ThrowsAsync<InvalidOperationException>(() => _service.BeoordeelAsync(2, 600, 1));
    }

    [Test]
    public async Task Beoordeel_GeldigeVraag_VraagtPreciesEenKeer()
    {
        await _service.BeoordeelAsync(2, 600, 4);

        _repositoryMock.Verify(r => r.AantalVerkochteTicketsAsync(2), Times.Once);
    }
}
