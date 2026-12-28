using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Behuizingen;
using WebApi.DTOs.Compatibiliteiten;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BehuizingController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<BehuizingController> _logger;

    public BehuizingController(IUnitOfWork uow, ILogger<BehuizingController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<BehuizingDto>>> GetAlle()
    {
        _logger.LogInformation("GET api/behuizing");

        return Ok((await _uow.BehuizingRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<BehuizingDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BehuizingDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/behuizing/{Id}", id);

        Behuizing? behuizing = await _uow.BehuizingRepository.GetByIdAsync(id);

        if (behuizing == null)
        {
            return NietGevonden(id);
        }

        return Ok(behuizing.Adapt<BehuizingDto>());
    }

    [HttpGet("{id}/compatibiliteiten")]
    public async Task<ActionResult<List<CompatibiliteitDto>>> GetCompatibiliteiten(int id)
    {
        _logger.LogInformation("GET api/behuizing/{Id}/compatibiliteiten", id);

        if (!await _uow.BehuizingRepository.ExistsAsync(id))
        {
            return NietGevonden(id);
        }

        return Ok((await _uow.BehuizingRepository.GetCompatibiliteitenAsync(id)).Adapt<List<CompatibiliteitDto>>());
    }

    [HttpGet("{id}/volprijs")]
    public async Task<ActionResult> GetVolPrijs(int id)
    {
        _logger.LogInformation("GET api/behuizing/{Id}/volprijs", id);

        if (!await _uow.BehuizingRepository.ExistsAsync(id))
        {
            return NietGevonden(id);
        }

        double totaalPrijs = await _uow.BehuizingRepository.GetVolPrijsAsync(id);

        return Ok(new { totaalPrijs });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/behuizing/{Id}", id);

        Behuizing? behuizing = await _uow.BehuizingRepository.GetByIdAsync(id);

        if (behuizing == null)
        {
            _logger.LogError("Geen behuizing om te verwijderen met Id {Id}", id);
            return NotFound($"We vonden geen behuizing met Id {id}.");
        }

        // eerst de koppelingen, dan de behuizing, en dan alles samen bewaren
        foreach (Compatibiliteit koppeling in await _uow.BehuizingRepository.GetCompatibiliteitenAsync(id))
        {
            _uow.CompatibiliteitRepository.Delete(koppeling);
        }

        _uow.BehuizingRepository.Delete(behuizing);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<BehuizingDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET api/behuizing/{Id}/details", id);

        Behuizing? behuizing = await _uow.BehuizingRepository.GetBehuizingMetVentilatorenAsync(id);

        if (behuizing == null)
        {
            return NietGevonden(id);
        }

        return Ok(behuizing.Adapt<BehuizingDetailsDto>());
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen behuizing met Id {Id}", id);
        return NotFound($"We vonden geen behuizing met Id {id}.");
    }
}
