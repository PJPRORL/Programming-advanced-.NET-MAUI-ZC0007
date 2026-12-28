using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using WebApi.Controllers;
using WebApi.DTOs.Tickets;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Tests.Controllers;

public class TicketControllerTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<ITicketRepository> _ticketRepoMock = null!;
    private TicketController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        // verse mocks voor elke test: geen test hangt af van een andere
        _uowMock = new Mock<IUnitOfWork>();
        _ticketRepoMock = new Mock<ITicketRepository>();

        _uowMock.Setup(u => u.TicketRepository).Returns(_ticketRepoMock.Object);

        _controller = new TicketController(_uowMock.Object, Mock.Of<ILogger<TicketController>>());
    }

    [Test]
    public async Task Wijzig_TicketBestaatNietEnFouteBody_Geeft404()
    {
        _ticketRepoMock.Setup(r => r.GetGeldigByIdAsync(99)).ReturnsAsync((Ticket?)null);
        _controller.ModelState.AddModelError("Naam", "Een ticket moet op naam staan.");

        ActionResult resultaat = await _controller.Wijzig(99, Body(5));

        Assert.That(resultaat, Is.InstanceOf<NotFoundResult>());
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Wijzig_TicketBestaatEnFouteBody_Geeft400()
    {
        _ticketRepoMock.Setup(r => r.GetGeldigByIdAsync(7)).ReturnsAsync(Ticket7());
        _controller.ModelState.AddModelError("Naam", "Een ticket moet op naam staan.");

        ActionResult resultaat = await _controller.Wijzig(7, Body(5));

        Assert.That(Fouten(resultaat).Errors.ContainsKey("Naam"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task Wijzig_TicketBlijftOpZijnStoel_Geeft204()
    {
        _ticketRepoMock.Setup(r => r.GetGeldigByIdAsync(7)).ReturnsAsync(Ticket7());

        // behalve voor ticket 7 zelf is rij 1 stoel 5 bezet
        _ticketRepoMock.Setup(r => r.IsPlaatsBezetAsync(2, 1, 5, It.Is<int>(id => id != 7))).ReturnsAsync(true);

        ActionResult resultaat = await _controller.Wijzig(7, Body(5));

        Assert.That(resultaat, Is.InstanceOf<NoContentResult>());
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task Wijzig_StoelIsVanEenAnder_GeeftFoutBijStoel()
    {
        _ticketRepoMock.Setup(r => r.GetGeldigByIdAsync(7)).ReturnsAsync(Ticket7());
        _ticketRepoMock.Setup(r => r.IsPlaatsBezetAsync(2, 1, 7, It.IsAny<int>())).ReturnsAsync(true);

        ActionResult resultaat = await _controller.Wijzig(7, Body(7));

        Assert.That(Fouten(resultaat).Errors.ContainsKey("Stoel"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    private static Ticket Ticket7()
    {
        return new Ticket { Id = 7, Naam = "Jonas Wouters", Rij = 1, Stoel = 5, Prijs = 30, ConcertId = 2 };
    }

    private static TicketUpdateDto Body(int stoel)
    {
        return new TicketUpdateDto { Naam = "Jonas Wouters", Rij = 1, Stoel = stoel, Prijs = 35 };
    }

    // een 400 met een lijst fouten per veld
    private static ValidationProblemDetails Fouten(ActionResult? resultaat)
    {
        ObjectResult? antwoord = resultaat as ObjectResult;
        Assert.That(antwoord?.Value, Is.InstanceOf<ValidationProblemDetails>());

        return (ValidationProblemDetails)antwoord!.Value!;
    }
}
