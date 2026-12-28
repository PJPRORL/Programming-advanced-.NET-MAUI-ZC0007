using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mapster;
using Moq;
using NUnit.Framework;
using WebApi.Configuration;
using WebApi.Controllers;
using WebApi.DTOs.Compatibiliteiten;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Tests.Controllers;

public class CompatibiliteitControllerTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<ICompatibiliteitRepository> _compatibiliteitRepoMock = null!;
    private Mock<IBehuizingRepository> _behuizingRepoMock = null!;
    private Mock<IVentilatorRepository> _ventilatorRepoMock = null!;
    private CompatibiliteitController _controller = null!;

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
        _compatibiliteitRepoMock = new Mock<ICompatibiliteitRepository>();
        _behuizingRepoMock = new Mock<IBehuizingRepository>();
        _ventilatorRepoMock = new Mock<IVentilatorRepository>();

        _uowMock.Setup(u => u.CompatibiliteitRepository).Returns(_compatibiliteitRepoMock.Object);
        _uowMock.Setup(u => u.BehuizingRepository).Returns(_behuizingRepoMock.Object);
        _uowMock.Setup(u => u.VentilatorRepository).Returns(_ventilatorRepoMock.Object);

        _controller = new CompatibiliteitController(_uowMock.Object, Mock.Of<ILogger<CompatibiliteitController>>());
    }

    [Test]
    public async Task Koppel_BehuizingEnVentilatorBestaanNiet_GeeftTweeFouten()
    {
        // Arrange: een mock zonder Setup geeft bij een bool vanzelf false
        CompatibiliteitWriteDto dto = new CompatibiliteitWriteDto { BehuizingId = 9, VentilatorId = 99, AantalPlaatsen = 4 };

        // Act
        ActionResult<CompatibiliteitDetailsDto> resultaat = await _controller.Koppel(dto);

        // Assert
        Assert.That(Fouten(resultaat.Result).Errors.Keys, Is.EquivalentTo(new[] { "BehuizingId", "VentilatorId" }));
        _compatibiliteitRepoMock.Verify(r => r.Add(It.IsAny<Compatibiliteit>()), Times.Never);
    }

    [Test]
    public async Task Koppel_KoppelingBestaatAl_GeeftFoutBijVentilator()
    {
        _behuizingRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _ventilatorRepoMock.Setup(r => r.ExistsAsync(2)).ReturnsAsync(true);
        _compatibiliteitRepoMock.Setup(r => r.BestaatKoppelingAsync(1, 2)).ReturnsAsync(true);

        ActionResult<CompatibiliteitDetailsDto> resultaat = await _controller.Koppel(new CompatibiliteitWriteDto { BehuizingId = 1, VentilatorId = 2, AantalPlaatsen = 2 });

        Assert.That(Fouten(resultaat.Result).Errors.ContainsKey("VentilatorId"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Koppel_GeldigeKoppeling_Geeft201MetDeNamen()
    {
        // Arrange
        _behuizingRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _ventilatorRepoMock.Setup(r => r.ExistsAsync(5)).ReturnsAsync(true);
        _compatibiliteitRepoMock.Setup(r => r.GetCompatibiliteitMetDetailsAsync(It.IsAny<int>())).ReturnsAsync(new Compatibiliteit
        {
            Id = 7,
            BehuizingId = 1,
            Behuizing = new Behuizing { Id = 1, Naam = "Silent Base" },
            VentilatorId = 5,
            Ventilator = new Ventilator { Id = 5, Merk = "Arctic" },
            AantalPlaatsen = 4
        });

        // Act
        ActionResult<CompatibiliteitDetailsDto> resultaat = await _controller.Koppel(new CompatibiliteitWriteDto { BehuizingId = 1, VentilatorId = 5, AantalPlaatsen = 4 });

        // Assert
        CreatedAtActionResult? gemaakt = resultaat.Result as CreatedAtActionResult;
        Assert.That(gemaakt, Is.Not.Null);

        CompatibiliteitDetailsDto? dto = gemaakt!.Value as CompatibiliteitDetailsDto;
        Assert.That(dto!.BehuizingNaam, Is.EqualTo("Silent Base"));
        Assert.That(dto.VentilatorMerk, Is.EqualTo("Arctic"));
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task Koppel_KijktDeJuisteBehuizingNa()
    {
        await _controller.Koppel(new CompatibiliteitWriteDto { BehuizingId = 9, VentilatorId = 5, AantalPlaatsen = 4 });

        _behuizingRepoMock.Verify(r => r.ExistsAsync(9), Times.Once);
    }

    // een 400 met een lijst fouten per veld
    private static ValidationProblemDetails Fouten(ActionResult? resultaat)
    {
        ObjectResult? antwoord = resultaat as ObjectResult;
        Assert.That(antwoord?.Value, Is.InstanceOf<ValidationProblemDetails>());

        return (ValidationProblemDetails)antwoord!.Value!;
    }
}
