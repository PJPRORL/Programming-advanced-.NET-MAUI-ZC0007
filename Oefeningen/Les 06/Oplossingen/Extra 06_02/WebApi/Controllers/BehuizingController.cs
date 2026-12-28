using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BehuizingController : ControllerBase
{
    private readonly IBehuizingRepository _behuizingRepository;
    private readonly ILogger<BehuizingController> _logger;

    public BehuizingController(
        IBehuizingRepository behuizingRepository,
        ILogger<BehuizingController> logger)
    {
        _behuizingRepository = behuizingRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Behuizing>>> GetAlle()
    {
        _logger.LogInformation("GET api/behuizing");

        return Ok(await _behuizingRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Behuizing>> GetById(int id)
    {
        _logger.LogInformation("GET api/behuizing/{Id}", id);

        Behuizing? behuizing = await _behuizingRepository.GetByIdAsync(id);

        if (behuizing == null)
        {
            return NietGevonden(id);
        }

        return Ok(behuizing);
    }

    [HttpGet("{id}/compatibiliteiten")]
    public async Task<ActionResult<List<Compatibiliteit>>> GetCompatibiliteiten(int id)
    {
        _logger.LogInformation("GET api/behuizing/{Id}/compatibiliteiten", id);

        if (await _behuizingRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        return Ok(await _behuizingRepository.GetCompatibiliteitenAsync(id));
    }

    [HttpGet("{id}/volprijs")]
    public async Task<ActionResult> GetVolPrijs(int id)
    {
        _logger.LogInformation("GET api/behuizing/{Id}/volprijs", id);

        if (await _behuizingRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        double totaalPrijs = await _behuizingRepository.GetVolPrijsAsync(id);

        return Ok(new { totaalPrijs });
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen behuizing met Id {Id}", id);
        return NotFound($"We vonden geen behuizing met Id {id}.");
    }
}
