using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ExamenRijschool.Controllers;
using ExamenRijschool.DTOs.Leerlingen;
using ExamenRijschool.Data;
using ExamenRijschool.Models;
using ExamenRijschool.Repositories;
using Moq;
using NUnit.Framework;

namespace ExamenRijschool.Tests;

public class LeerlingControllerTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<ILeerlingRepository> _leerlingRepoMock = null!;
    private Mock<IInstructeurRepository> _instructeurRepoMock = null!;
    private LeerlingController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        // verse mocks voor elke test: geen test hangt af van een andere
        _uowMock = new Mock<IUnitOfWork>();
        _leerlingRepoMock = new Mock<ILeerlingRepository>();
        _instructeurRepoMock = new Mock<IInstructeurRepository>();

        _uowMock.Setup(u => u.LeerlingRepository).Returns(_leerlingRepoMock.Object);
        _uowMock.Setup(u => u.InstructeurRepository).Returns(_instructeurRepoMock.Object);

        _controller = new LeerlingController(_uowMock.Object, Mock.Of<ILogger<LeerlingController>>());
    }

    [Test]
    public async Task GetById_LeerlingBestaat_Geeft200MetNaamVanInstructeur()
    {
        // Arrange
        _leerlingRepoMock.Setup(r => r.GetMetInstructeurAsync(1)).ReturnsAsync(new Leerling { Id = 1, Naam = "Peeters", InstructeurId = 1, Instructeur = new Instructeur { Id = 1, Naam = "Claes" } });

        // Act
        ActionResult<LeerlingDto> resultaat = await _controller.GetById(1);

        // Assert
        OkObjectResult? ok = resultaat.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);

        LeerlingDto? dto = ok!.Value as LeerlingDto;
        Assert.That(dto!.InstructeurNaam, Is.EqualTo("Claes"));
    }

    [Test]
    public async Task GetById_LeerlingBestaatNiet_Geeft404()
    {
        _leerlingRepoMock.Setup(r => r.GetMetInstructeurAsync(99)).ReturnsAsync((Leerling?)null);

        ActionResult<LeerlingDto> resultaat = await _controller.GetById(99);

        Assert.That(resultaat.Result, Is.InstanceOf<NotFoundObjectResult>());
    }

    [Test]
    public async Task VoegToe_InstructeurBestaatNiet_GeeftFoutEnBewaartNiets()
    {
        _instructeurRepoMock.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

        ActionResult<LeerlingDto> resultaat = await _controller.VoegToe(Body(99));

        Assert.That(Fouten(resultaat.Result).Errors.ContainsKey("InstructeurId"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task VoegToe_InstructeurHeeftDrieLeerlingen_GeeftFoutEnBewaartNiets()
    {
        _instructeurRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _instructeurRepoMock.Setup(r => r.CountLeerlingenAsync(1)).ReturnsAsync(3);

        ActionResult<LeerlingDto> resultaat = await _controller.VoegToe(Body(1));

        Assert.That(Fouten(resultaat.Result).Errors.ContainsKey("InstructeurId"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task VoegToe_GeldigeLeerling_Geeft201EnBewaartEenKeer()
    {
        // Arrange
        _instructeurRepoMock.Setup(r => r.ExistsAsync(4)).ReturnsAsync(true);
        _instructeurRepoMock.Setup(r => r.CountLeerlingenAsync(4)).ReturnsAsync(0);
        _leerlingRepoMock.Setup(r => r.GetExistingIdsAsync()).ReturnsAsync(new[] { 1, 2, 3, 4, 5, 6 });
        _leerlingRepoMock.Setup(r => r.GetMetInstructeurAsync(7)).ReturnsAsync(new Leerling { Id = 7, Naam = "Smets", InstructeurId = 4 });

        // Act
        ActionResult<LeerlingDto> resultaat = await _controller.VoegToe(Body(4));

        // Assert
        Assert.That(resultaat.Result, Is.InstanceOf<CreatedAtActionResult>());
        _leerlingRepoMock.Verify(r => r.Add(It.Is<Leerling>(l => l.Id == 7)), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    private static LeerlingWriteDto Body(int instructeurId)
    {
        return new LeerlingWriteDto { Naam = "Smets", Voornaam = "Lien", Email = "lien.smets@mail.com", Geboortedatum = new DateTime(2007, 12, 1, 0, 0, 0, DateTimeKind.Utc), InstructeurId = instructeurId };
    }

    // een 400 met een lijst fouten per veld
    private static ValidationProblemDetails Fouten(ActionResult? resultaat)
    {
        ObjectResult? antwoord = resultaat as ObjectResult;
        Assert.That(antwoord?.Value, Is.InstanceOf<ValidationProblemDetails>());

        return (ValidationProblemDetails)antwoord!.Value!;
    }
}
