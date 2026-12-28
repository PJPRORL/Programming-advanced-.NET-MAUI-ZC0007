using Moq;
using NUnit.Framework;
using WebApi.Data;
using WebApi.Repositories;
using WebApi.Services;

namespace WebApi.Tests.Services;

public class KlantkortingServiceTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IBestellingRepository> _repositoryMock = null!;
    private KlantkortingService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _uowMock = new Mock<IUnitOfWork>();
        _repositoryMock = new Mock<IBestellingRepository>();
        _uowMock.Setup(u => u.BestellingRepository).Returns(_repositoryMock.Object);

        _service = new KlantkortingService(_uowMock.Object);
    }

    [TestCase(0, 200.00, 0, 0.00, 200.00)]
    [TestCase(3, 200.00, 5, 10.00, 190.00)]
    [TestCase(1, 1200.00, 2, 24.00, 1176.00)]
    [TestCase(5, 2000.00, 7, 100.00, 1900.00)]
    [TestCase(3, 0.00, 5, 0.00, 0.00)]
    public async Task Bereken_GeldigeVraag_GeeftDeJuisteKorting(int bestellingen, decimal bedrag, int percentage, decimal korting, decimal teBetalen)
    {
        // Arrange
        _repositoryMock.Setup(r => r.AantalBestellingenVanKlantAsync("An Vermeulen")).ReturnsAsync(bestellingen);

        // Act
        KortingResultaat resultaat = await _service.BerekenAsync("An Vermeulen", bedrag);

        // Assert
        Assert.That(resultaat.Kortingspercentage, Is.EqualTo(percentage));
        Assert.That(resultaat.Korting, Is.EqualTo(korting));
        Assert.That(resultaat.TeBetalen, Is.EqualTo(teBetalen));
    }

    [Test]
    public void Bereken_NegatiefBedrag_GooitExceptionEnVraagtNiets()
    {
        // ThrowsAsync: de methode is async
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.BerekenAsync("An Vermeulen", -5m));

        _repositoryMock.Verify(r => r.AantalBestellingenVanKlantAsync(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void Bereken_LegeKlantnaam_GooitExceptionEnVraagtNiets()
    {
        Assert.ThrowsAsync<ArgumentException>(() => _service.BerekenAsync("   ", 200m));

        _repositoryMock.Verify(r => r.AantalBestellingenVanKlantAsync(It.IsAny<string>()), Times.Never);
    }

    [Test]
    public void Bereken_NegatiefAantalUitDeRepository_GooitException()
    {
        _repositoryMock.Setup(r => r.AantalBestellingenVanKlantAsync("An Vermeulen")).ReturnsAsync(-1);

        Assert.ThrowsAsync<InvalidOperationException>(() => _service.BerekenAsync("An Vermeulen", 200m));
    }

    [Test]
    public async Task Bereken_GeldigeVraag_VraagtPreciesEenKeer()
    {
        await _service.BerekenAsync("An Vermeulen", 200m);

        _repositoryMock.Verify(r => r.AantalBestellingenVanKlantAsync("An Vermeulen"), Times.Once);
    }
}
