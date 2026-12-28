using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Mapster;
using Moq;
using NUnit.Framework;
using WebApi.Configuration;
using WebApi.Controllers;
using WebApi.DTOs.Ventilatoren;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Tests.Controllers;

public class VentilatorControllerTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IVentilatorRepository> _ventilatorRepoMock = null!;
    private Mock<IWijzigingRepository> _wijzigingRepoMock = null!;
    private VentilatorController _controller = null!;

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
        _ventilatorRepoMock = new Mock<IVentilatorRepository>();
        _wijzigingRepoMock = new Mock<IWijzigingRepository>();

        _uowMock.Setup(u => u.VentilatorRepository).Returns(_ventilatorRepoMock.Object);
        _uowMock.Setup(u => u.WijzigingRepository).Returns(_wijzigingRepoMock.Object);

        _controller = new VentilatorController(_uowMock.Object, Mock.Of<ILogger<VentilatorController>>());
    }

    [Test]
    public async Task Wijzig_Afmeting92_GeeftFoutEnGeenHistoriek()
    {
        _ventilatorRepoMock.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(new Ventilator { Id = 2, Merk = "be quiet!", AfmetingInMm = 140 });

        ActionResult resultaat = await _controller.Wijzig(2, new VentilatorWriteDto { Merk = "be quiet!", AfmetingInMm = 92, Verlichting = "geen", Prijs = 24.9 });

        Assert.That(Fouten(resultaat).Errors.ContainsKey("AfmetingInMm"), Is.True);
        _wijzigingRepoMock.Verify(r => r.Add(It.IsAny<Wijziging>()), Times.Never);
    }

    [Test]
    public async Task VoegToe_GeldigeVentilator_ZetEenRegelInDeHistoriek()
    {
        ActionResult<VentilatorDto> resultaat = await _controller.VoegToe(new VentilatorWriteDto { Merk = "Arctic", AfmetingInMm = 120, Verlichting = "geen", Prijs = 9.99 });

        Assert.That(resultaat.Result, Is.InstanceOf<CreatedAtActionResult>());
        _wijzigingRepoMock.Verify(r => r.Add(It.Is<Wijziging>(w => w.Actie == "toegevoegd")), Times.Once);
    }

    // een 400 met een lijst fouten per veld
    private static ValidationProblemDetails Fouten(ActionResult? resultaat)
    {
        ObjectResult? antwoord = resultaat as ObjectResult;
        Assert.That(antwoord?.Value, Is.InstanceOf<ValidationProblemDetails>());

        return (ValidationProblemDetails)antwoord!.Value!;
    }
}
