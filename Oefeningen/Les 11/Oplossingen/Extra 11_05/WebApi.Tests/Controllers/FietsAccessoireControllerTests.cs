using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mapster;
using Moq;
using NUnit.Framework;
using WebApi.Configuration;
using WebApi.Controllers;
using WebApi.DTOs.FietsAccessoires;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Tests.Controllers;

public class FietsAccessoireControllerTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IFietsAccessoireRepository> _koppelingRepoMock = null!;
    private Mock<IFietsRepository> _fietsRepoMock = null!;
    private Mock<IAccessoireRepository> _accessoireRepoMock = null!;
    private FietsAccessoireController _controller = null!;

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
        _koppelingRepoMock = new Mock<IFietsAccessoireRepository>();
        _fietsRepoMock = new Mock<IFietsRepository>();
        _accessoireRepoMock = new Mock<IAccessoireRepository>();

        _uowMock.Setup(u => u.FietsAccessoireRepository).Returns(_koppelingRepoMock.Object);
        _uowMock.Setup(u => u.FietsRepository).Returns(_fietsRepoMock.Object);
        _uowMock.Setup(u => u.AccessoireRepository).Returns(_accessoireRepoMock.Object);

        _controller = new FietsAccessoireController(_uowMock.Object, Mock.Of<ILogger<FietsAccessoireController>>());
    }

    [Test]
    public async Task Koppel_FietsEnAccessoireBestaanNiet_GeeftTweeFouten()
    {
        ActionResult<FietsAccessoireDetailsDto> resultaat = await _controller.Koppel(Body(9, 99));

        Assert.That(Fouten(resultaat.Result).Errors.Keys, Is.EquivalentTo(new[] { "FietsId", "AccessoireId" }));
        _koppelingRepoMock.Verify(r => r.Add(It.IsAny<FietsAccessoire>()), Times.Never);
    }

    [Test]
    public async Task Koppel_FietsIsVerhuurd_GeeftFoutBijFiets()
    {
        _fietsRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(new Fiets { Id = 3, IsBeschikbaar = false });
        _accessoireRepoMock.Setup(r => r.ExistsAsync(2)).ReturnsAsync(true);

        ActionResult<FietsAccessoireDetailsDto> resultaat = await _controller.Koppel(Body(3, 2));

        Assert.That(Fouten(resultaat.Result).Errors.ContainsKey("FietsId"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Koppel_GeldigeKoppeling_Geeft201MetDeNamen()
    {
        // Arrange
        Fiets fiets = new Fiets { Id = 5, Type = "stadsfiets", IsBeschikbaar = true };
        _fietsRepoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(fiets);
        _accessoireRepoMock.Setup(r => r.ExistsAsync(2)).ReturnsAsync(true);
        _koppelingRepoMock.Setup(r => r.GetExistingIdsAsync()).ReturnsAsync(new[] { 1, 2, 3, 4, 5, 6 });
        _koppelingRepoMock.Setup(r => r.GetKoppelingMetDetailsAsync(7)).ReturnsAsync(new FietsAccessoire
        {
            Id = 7,
            FietsId = 5,
            Fiets = fiets,
            AccessoireId = 2,
            Accessoire = new Accessoire { Id = 2, Naam = "helm" },
            Aantal = 1
        });

        // Act
        ActionResult<FietsAccessoireDetailsDto> resultaat = await _controller.Koppel(Body(5, 2));

        // Assert
        CreatedAtActionResult? gemaakt = resultaat.Result as CreatedAtActionResult;
        Assert.That(gemaakt, Is.Not.Null);

        FietsAccessoireDetailsDto? dto = gemaakt!.Value as FietsAccessoireDetailsDto;
        Assert.That(dto!.FietsType, Is.EqualTo("stadsfiets"));
        Assert.That(dto.AccessoireNaam, Is.EqualTo("helm"));
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task Koppel_KijktDeJuisteFietsNa()
    {
        await _controller.Koppel(Body(9, 2));

        _fietsRepoMock.Verify(r => r.GetByIdAsync(9), Times.Once);
    }

    private static FietsAccessoireWriteDto Body(int fietsId, int accessoireId)
    {
        return new FietsAccessoireWriteDto { FietsId = fietsId, AccessoireId = accessoireId, Aantal = 1 };
    }

    // een 400 met een lijst fouten per veld
    private static ValidationProblemDetails Fouten(ActionResult? resultaat)
    {
        ObjectResult? antwoord = resultaat as ObjectResult;
        Assert.That(antwoord?.Value, Is.InstanceOf<ValidationProblemDetails>());

        return (ValidationProblemDetails)antwoord!.Value!;
    }
}
