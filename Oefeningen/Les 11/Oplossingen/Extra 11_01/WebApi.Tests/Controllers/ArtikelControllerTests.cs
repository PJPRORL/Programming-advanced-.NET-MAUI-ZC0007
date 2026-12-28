using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using WebApi.Controllers;
using WebApi.DTOs.Artikelen;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Tests.Controllers;

public class ArtikelControllerTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IArtikelRepository> _artikelRepoMock = null!;
    private Mock<ILeverancierRepository> _leverancierRepoMock = null!;
    private ArtikelController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        // verse mocks voor elke test: geen test hangt af van een andere
        _uowMock = new Mock<IUnitOfWork>();
        _artikelRepoMock = new Mock<IArtikelRepository>();
        _leverancierRepoMock = new Mock<ILeverancierRepository>();

        _uowMock.Setup(u => u.ArtikelRepository).Returns(_artikelRepoMock.Object);
        _uowMock.Setup(u => u.LeverancierRepository).Returns(_leverancierRepoMock.Object);

        _controller = new ArtikelController(_uowMock.Object, Mock.Of<ILogger<ArtikelController>>());
    }

    [Test]
    public async Task GetById_ArtikelBestaat_Geeft200MetArtikelDto()
    {
        // Arrange
        _artikelRepoMock.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(new Artikel { Id = 4, Naam = "Ryzen 7 7800X3D" });

        // Act
        ActionResult<ArtikelDto> resultaat = await _controller.GetById(4);

        // Assert
        OkObjectResult? ok = resultaat.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);

        ArtikelDto? dto = ok!.Value as ArtikelDto;
        Assert.That(dto!.Naam, Is.EqualTo("Ryzen 7 7800X3D"));
    }

    [TestCase(0)]
    [TestCase(99)]
    public async Task GetById_ArtikelBestaatNiet_Geeft404MetBericht(int id)
    {
        _artikelRepoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync((Artikel?)null);

        ActionResult<ArtikelDto> resultaat = await _controller.GetById(id);

        NotFoundObjectResult? nietGevonden = resultaat.Result as NotFoundObjectResult;
        Assert.That(nietGevonden, Is.Not.Null);
        Assert.That(nietGevonden!.Value, Is.EqualTo($"We vonden geen artikel met Id {id}."));
    }

    [Test]
    public async Task VoegToe_GeldigArtikel_Geeft201EnBewaartEenKeer()
    {
        // Arrange
        _leverancierRepoMock.Setup(r => r.ExistsAsync(4)).ReturnsAsync(true);

        // Act
        ActionResult<ArtikelDto> resultaat = await _controller.VoegToe(NieuwArtikel(4));

        // Assert
        Assert.That(resultaat.Result, Is.InstanceOf<CreatedAtActionResult>());
        _artikelRepoMock.Verify(r => r.Add(It.Is<Artikel>(a => a.Naam == "Freezer 36")), Times.Once);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task VoegToe_LeverancierBestaatNiet_GeeftFoutEnBewaartNiets()
    {
        _leverancierRepoMock.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

        await _controller.VoegToe(NieuwArtikel(99));

        Assert.That(_controller.ModelState.ContainsKey("LeverancierId"), Is.True);
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }

    private static ArtikelWriteDto NieuwArtikel(int leverancierId)
    {
        return new ArtikelWriteDto { Naam = "Freezer 36", Merk = "Arctic", Soort = "koeler", Prijs = 34.99, AantalOpVoorraad = 8, Garantiejaren = 6, LeverancierId = leverancierId };
    }
}
