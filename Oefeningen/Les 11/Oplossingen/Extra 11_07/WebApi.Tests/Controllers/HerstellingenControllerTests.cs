using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mapster;
using Moq;
using NUnit.Framework;
using WebApi.Configuration;
using WebApi.Controllers;
using WebApi.DTOs.HerstelOnderdelen;
using WebApi.DTOs.Herstellingen;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Tests.Controllers;

public class HerstellingenControllerTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IHerstellingRepository> _herstellingRepoMock = null!;
    private Mock<ITechniekerRepository> _techniekerRepoMock = null!;
    private Mock<IOnderdeelRepository> _onderdeelRepoMock = null!;
    private Mock<IGenericRepository<HerstelOnderdeel>> _lijnRepoMock = null!;
    private HerstellingenController _controller = null!;

    [OneTimeSetUp]
    public void LaadMapster()
    {
        // Program.cs draait niet in een test: laad de regels van MapperProfile hier zelf
        TypeAdapterConfig.GlobalSettings.Scan(typeof(MapperProfile).Assembly);
    }

    [SetUp]
    public void SetUp()
    {
        // verse mocks voor elke test: geen test hangt af van een andere
        _uowMock = new Mock<IUnitOfWork>();
        _herstellingRepoMock = new Mock<IHerstellingRepository>();
        _techniekerRepoMock = new Mock<ITechniekerRepository>();
        _onderdeelRepoMock = new Mock<IOnderdeelRepository>();
        _lijnRepoMock = new Mock<IGenericRepository<HerstelOnderdeel>>();

        _uowMock.Setup(u => u.HerstellingRepository).Returns(_herstellingRepoMock.Object);
        _uowMock.Setup(u => u.TechniekerRepository).Returns(_techniekerRepoMock.Object);
        _uowMock.Setup(u => u.OnderdeelRepository).Returns(_onderdeelRepoMock.Object);
        _uowMock.Setup(u => u.HerstelOnderdeelRepository).Returns(_lijnRepoMock.Object);

        _controller = new HerstellingenController(_uowMock.Object, Mock.Of<ILogger<HerstellingenController>>());
    }

    [Test]
    public async Task Post_TechniekerBestaatNiet_GeeftFoutEnVoegtNietsToe()
    {
        _techniekerRepoMock.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

        ActionResult<HerstellingDto> resultaat = await _controller.PostHerstelling(Body(99));

        Assert.That(Fouten(resultaat.Result).Errors.ContainsKey("TechniekerId"), Is.True);
        _herstellingRepoMock.Verify(r => r.Add(It.IsAny<Herstelling>()), Times.Never);
    }

    [Test]
    public async Task Post_TechniekerHeeftTweeOpenHerstellingen_GeeftFoutEnBewaartNiets()
    {
        ZetTechnieker(2, 2);

        ActionResult<HerstellingDto> resultaat = await _controller.PostHerstelling(Body(2));

        Assert.That(Fouten(resultaat.Result).Errors.ContainsKey("TechniekerId"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Post_GeldigeHerstelling_Geeft201MetStatusOntvangen()
    {
        // Arrange
        ZetTechnieker(4, 0);
        _herstellingRepoMock.Setup(r => r.GetExistingIdsAsync()).ReturnsAsync(new[] { 1, 2, 3, 4, 5, 6 });

        // Act
        ActionResult<HerstellingDto> resultaat = await _controller.PostHerstelling(Body(4));

        // Assert
        CreatedAtActionResult? gemaakt = resultaat.Result as CreatedAtActionResult;
        Assert.That(gemaakt, Is.Not.Null);

        HerstellingDto? dto = gemaakt!.Value as HerstellingDto;
        Assert.That(dto!.Status, Is.EqualTo("Ontvangen"));
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task Put_EigenTechniekerMetTweeOpenHerstellingen_Geeft204()
    {
        ZetTechnieker(2, 2);
        _herstellingRepoMock.Setup(r => r.GetByIdAsync(6)).ReturnsAsync(new Herstelling { Id = 6, Status = "In behandeling", TechniekerId = 2 });

        ActionResult resultaat = await _controller.PutHerstelling(6, Body(2));

        Assert.That(resultaat, Is.InstanceOf<NoContentResult>());
    }

    [Test]
    public async Task Put_NaarTechniekerMetTweeOpenHerstellingen_VerandertNiets()
    {
        Herstelling herstelling = new Herstelling { Id = 1, Status = "In behandeling", TechniekerId = 1 };
        ZetTechnieker(2, 2);
        _herstellingRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(herstelling);

        ActionResult resultaat = await _controller.PutHerstelling(1, Body(2));

        Assert.That(Fouten(resultaat).Errors.ContainsKey("TechniekerId"), Is.True);
        Assert.That(herstelling.TechniekerId, Is.EqualTo(1));
    }

    [Test]
    public async Task Put_HerstellingBestaatNietEnFouteBody_Geeft404()
    {
        _herstellingRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Herstelling?)null);
        _controller.ModelState.AddModelError("KlantNaam", "Een herstelling moet een klantnaam hebben.");

        ActionResult resultaat = await _controller.PutHerstelling(99, Body(4));

        Assert.That(resultaat, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task PostOnderdeel_HerstellingIsAfgehaald_GeeftFoutBijHerstelling()
    {
        _herstellingRepoMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(new Herstelling { Id = 4, Status = "Afgehaald" });

        ActionResult<HerstelOnderdeelDto> resultaat = await _controller.VoegOnderdeelToe(4, new HerstelOnderdeelWriteDto { OnderdeelId = 5, Aantal = 1 });

        Assert.That(Fouten(resultaat.Result).Errors.ContainsKey("Herstelling"), Is.True);
    }

    [Test]
    public async Task PostOnderdeel_GeldigOnderdeel_Geeft201MetTotaalprijs()
    {
        // Arrange
        _herstellingRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Herstelling { Id = 1, Status = "In behandeling" });
        _onderdeelRepoMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(new Onderdeel { Id = 4, Naam = "Ventilator 120 mm", Prijs = 12.25m });
        _lijnRepoMock.Setup(r => r.GetExistingIdsAsync()).ReturnsAsync(new[] { 1, 2 });

        // Act
        ActionResult<HerstelOnderdeelDto> resultaat = await _controller.VoegOnderdeelToe(1, new HerstelOnderdeelWriteDto { OnderdeelId = 4, Aantal = 2 });

        // Assert
        CreatedAtActionResult? gemaakt = resultaat.Result as CreatedAtActionResult;
        Assert.That(gemaakt, Is.Not.Null);

        HerstelOnderdeelDto? dto = gemaakt!.Value as HerstelOnderdeelDto;
        Assert.That(dto!.OnderdeelNaam, Is.EqualTo("Ventilator 120 mm"));
        Assert.That(dto.TotaalPrijs, Is.EqualTo(24.50m));
    }

    [Test]
    public async Task Post_VraagtHetAantalOpenHerstellingenPreciesEenKeer()
    {
        ZetTechnieker(2, 2);

        await _controller.PostHerstelling(Body(2));

        _herstellingRepoMock.Verify(r => r.CountOpenByTechniekerAsync(2), Times.Once);
    }

    private void ZetTechnieker(int id, int aantalOpen)
    {
        _techniekerRepoMock.Setup(r => r.ExistsAsync(id)).ReturnsAsync(true);
        _herstellingRepoMock.Setup(r => r.CountOpenByTechniekerAsync(id)).ReturnsAsync(aantalOpen);
    }

    private static HerstellingWriteDto Body(int techniekerId)
    {
        return new HerstellingWriteDto { KlantNaam = "Hermans", Toestel = "Tablet", Probleem = "Scherm reageert niet", Kostprijs = 64.5, TechniekerId = techniekerId };
    }

    // een 400 met een lijst fouten per veld
    private static ValidationProblemDetails Fouten(ActionResult? resultaat)
    {
        ObjectResult? antwoord = resultaat as ObjectResult;
        Assert.That(antwoord?.Value, Is.InstanceOf<ValidationProblemDetails>());

        return (ValidationProblemDetails)antwoord!.Value!;
    }
}
