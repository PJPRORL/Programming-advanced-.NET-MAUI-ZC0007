using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using WebApi.Controllers;
using WebApi.DTOs.Dieren;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Tests.Controllers;

public class DierControllerTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IDierRepository> _dierRepoMock = null!;
    private Mock<IVerblijfRepository> _verblijfRepoMock = null!;
    private DierController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        // verse mocks voor elke test: geen test hangt af van een andere
        _uowMock = new Mock<IUnitOfWork>();
        _dierRepoMock = new Mock<IDierRepository>();
        _verblijfRepoMock = new Mock<IVerblijfRepository>();

        _uowMock.Setup(u => u.DierRepository).Returns(_dierRepoMock.Object);
        _uowMock.Setup(u => u.VerblijfRepository).Returns(_verblijfRepoMock.Object);

        _controller = new DierController(_uowMock.Object, Mock.Of<ILogger<DierController>>());
    }

    [TestCase(0)]
    [TestCase(99)]
    public async Task GetById_DierBestaatNiet_Geeft404ZonderBody(int id)
    {
        _dierRepoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Dier?)null);

        ActionResult<DierDto> resultaat = await _controller.GetById(id);

        Assert.That(resultaat.Result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task VoegToe_ErIsPlaats_Geeft201EnBewaartEenKeer()
    {
        // Arrange
        ZetVerblijf(3, 5, 1);
        _dierRepoMock.Setup(r => r.GetExistingIdsAsync()).ReturnsAsync(new[] { 1, 2, 3 });

        // Act
        ActionResult<DierDto> resultaat = await _controller.VoegToe(Body(3));

        // Assert
        Assert.That(resultaat.Result, Is.InstanceOf<CreatedAtActionResult>());
        _dierRepoMock.Verify(r => r.Add(It.IsAny<Dier>()), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task VoegToe_VerblijfIsVol_GeeftFoutEnBewaartNiets()
    {
        ZetVerblijf(5, 2, 2);

        ActionResult<DierDto> resultaat = await _controller.VoegToe(Body(5));

        Assert.That(Fouten(resultaat.Result).Errors.ContainsKey("VerblijfId"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Wijzig_DierBlijftInVolVerblijf_Geeft204()
    {
        ZetVerblijf(5, 2, 2);
        _dierRepoMock.Setup(r => r.GetByIdAsync(8)).ReturnsAsync(new Dier { Id = 8, VerblijfId = 5 });

        ActionResult resultaat = await _controller.Wijzig(8, Body(5));

        Assert.That(resultaat, Is.InstanceOf<NoContentResult>());
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task Wijzig_DierNaarVolVerblijf_GeeftFoutEnBewaartNiets()
    {
        ZetVerblijf(5, 2, 2);
        _dierRepoMock.Setup(r => r.GetByIdAsync(7)).ReturnsAsync(new Dier { Id = 7, VerblijfId = 3 });

        ActionResult resultaat = await _controller.Wijzig(7, Body(5));

        Assert.That(Fouten(resultaat).Errors.ContainsKey("VerblijfId"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    // een verblijf klaarzetten: twee Setups die altijd samen horen
    private void ZetVerblijf(int id, int capaciteit, int aantalDieren)
    {
        _verblijfRepoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(new Verblijf { Id = id, Naam = "Verblijf", Capaciteit = capaciteit });
        _dierRepoMock.Setup(r => r.CountByVerblijfAsync(id)).ReturnsAsync(aantalDieren);
    }

    private static DierWriteDto Body(int verblijfId)
    {
        return new DierWriteDto { Naam = "Pluis", Soort = "konijn", LeeftijdInJaren = 1, VerblijfId = verblijfId };
    }

    // een 400 met een lijst fouten per veld
    private static ValidationProblemDetails Fouten(ActionResult? resultaat)
    {
        ObjectResult? antwoord = resultaat as ObjectResult;
        Assert.That(antwoord?.Value, Is.InstanceOf<ValidationProblemDetails>());

        return (ValidationProblemDetails)antwoord!.Value!;
    }
}
