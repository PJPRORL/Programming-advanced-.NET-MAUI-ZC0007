using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;

namespace PakketApi.Tests;

public class PakkettenControllerTests
{
    private Mock<IPakketRepository> _repositoryMock = null!;
    private PakkettenController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _repositoryMock = new Mock<IPakketRepository>();

        // .Object is de nep-repository zelf
        _controller = new PakkettenController(_repositoryMock.Object);
    }

    [Test]
    public async Task GetStatus_PakketBestaat_Geeft200MetDeStatus()
    {
        // Arrange
        _repositoryMock.Setup(r => r.ZoekOpIdAsync(7)).ReturnsAsync(new Pakket { Id = 7, Status = "Onderweg" });

        // Act
        ActionResult<string> resultaat = await _controller.GetStatus(7);

        // Assert
        OkObjectResult? ok = resultaat.Result as OkObjectResult;
        Assert.That(ok, Is.Not.Null);
        Assert.That(ok!.Value, Is.EqualTo("Onderweg"));
        _repositoryMock.Verify(r => r.ZoekOpIdAsync(7), Times.Once);
    }

    [Test]
    public async Task GetStatus_PakketBestaatNiet_Geeft404()
    {
        // Arrange
        _repositoryMock.Setup(r => r.ZoekOpIdAsync(99)).ReturnsAsync((Pakket?)null);

        // Act
        ActionResult<string> resultaat = await _controller.GetStatus(99);

        // Assert
        Assert.That(resultaat.Result, Is.InstanceOf<NotFoundResult>());
        _repositoryMock.Verify(r => r.ZoekOpIdAsync(99), Times.Once);
    }
}
