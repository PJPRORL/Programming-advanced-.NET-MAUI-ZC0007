using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using WebApi.Controllers;
using WebApi.DTOs.Bestellijnen;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Tests.Controllers;

public class BestellijnControllerTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IBestellijnRepository> _bestellijnRepoMock = null!;
    private BestellijnController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        // verse mocks voor elke test: geen test hangt af van een andere
        _uowMock = new Mock<IUnitOfWork>();
        _bestellijnRepoMock = new Mock<IBestellijnRepository>();

        _uowMock.Setup(u => u.BestellijnRepository).Returns(_bestellijnRepoMock.Object);

        _controller = new BestellijnController(_uowMock.Object, Mock.Of<ILogger<BestellijnController>>());
    }

    [Test]
    public async Task Wijzig_LijnBestaatNietEnFouteBody_Geeft404()
    {
        // Arrange: Data Annotations draaien niet in een unit test, dus zetten we de fout er zelf in
        _bestellijnRepoMock.Setup(r => r.GetActiefByIdAsync(99)).ReturnsAsync((Bestellijn?)null);
        _controller.ModelState.AddModelError("StukPrijs", "De stukprijs moet groter zijn dan 0.");

        // Act
        ActionResult resultaat = await _controller.Wijzig(99, Body(2));

        // Assert
        NotFoundObjectResult? nietGevonden = resultaat as NotFoundObjectResult;
        Assert.That(nietGevonden?.Value, Is.EqualTo("We vonden geen actieve bestellijn met Id 99."));
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Wijzig_LijnBestaatEnFouteBody_Geeft400()
    {
        _bestellijnRepoMock.Setup(r => r.GetActiefByIdAsync(7)).ReturnsAsync(Lijn7());
        _controller.ModelState.AddModelError("StukPrijs", "De stukprijs moet groter zijn dan 0.");

        ActionResult resultaat = await _controller.Wijzig(7, Body(2));

        Assert.That(Fouten(resultaat).Errors.ContainsKey("StukPrijs"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Wijzig_GeldigeBody_VerandertEnkelWatMag()
    {
        Bestellijn lijn = Lijn7();
        _bestellijnRepoMock.Setup(r => r.GetActiefByIdAsync(7)).ReturnsAsync(lijn);

        ActionResult resultaat = await _controller.Wijzig(7, Body(2));

        Assert.That(resultaat, Is.InstanceOf<NoContentResult>());
        Assert.That(lijn.Aantal, Is.EqualTo(2));
        Assert.That(lijn.IsActief, Is.True);
        Assert.That(lijn.BestellingId, Is.EqualTo(3));
    }

    private static Bestellijn Lijn7()
    {
        return new Bestellijn { Id = 7, Omschrijving = "Koeler", Aantal = 1, StukPrijs = 109.95, IsActief = true, BestellingId = 3 };
    }

    private static BestellijnUpdateDto Body(int aantal)
    {
        return new BestellijnUpdateDto { Omschrijving = "Koeler", Aantal = aantal, StukPrijs = 109.95 };
    }

    // een 400 met een lijst fouten per veld
    private static ValidationProblemDetails Fouten(ActionResult? resultaat)
    {
        ObjectResult? antwoord = resultaat as ObjectResult;
        Assert.That(antwoord?.Value, Is.InstanceOf<ValidationProblemDetails>());

        return (ValidationProblemDetails)antwoord!.Value!;
    }
}
