using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using WebApi.Controllers;
using WebApi.DTOs.Fietsen;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Tests.Controllers;

public class FietsControllerTests
{
    private Mock<IUnitOfWork> _uowMock = null!;
    private Mock<IFietsRepository> _fietsRepoMock = null!;
    private FietsController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        // verse mocks voor elke test: geen test hangt af van een andere
        _uowMock = new Mock<IUnitOfWork>();
        _fietsRepoMock = new Mock<IFietsRepository>();

        _uowMock.Setup(u => u.FietsRepository).Returns(_fietsRepoMock.Object);

        _controller = new FietsController(_uowMock.Object, Mock.Of<ILogger<FietsController>>());
    }

    [Test]
    public async Task Wijzig_VerhuurdeFiets_BlijftVerhuurd()
    {
        // Arrange: met een beschikbare fiets zou een fout hier niet opvallen
        Fiets fiets = new Fiets { Id = 3, Type = "e-bike", Framemaat = 56, PrijsPerDag = 25, IsBeschikbaar = false };
        _fietsRepoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(fiets);

        // Act
        ActionResult resultaat = await _controller.Wijzig(3, new FietsWriteDto { Type = "e-bike", Framemaat = 58, PrijsPerDag = 25 });

        // Assert
        Assert.That(resultaat, Is.InstanceOf<NoContentResult>());
        Assert.That(fiets.Framemaat, Is.EqualTo(58));
        Assert.That(fiets.IsBeschikbaar, Is.False);
    }

    [Test]
    public async Task Wijzig_FietsBestaatNiet_Geeft404EnBewaartNiets()
    {
        _fietsRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Fiets?)null);

        ActionResult resultaat = await _controller.Wijzig(99, new FietsWriteDto { Type = "e-bike", Framemaat = 58, PrijsPerDag = 25 });

        Assert.That(resultaat, Is.InstanceOf<NotFoundResult>());
        _uowMock.Verify(u => u.SaveChangesAsync(), Times.Never);
    }
}
