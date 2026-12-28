using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("verblijven")]
public class VerblijfController : ControllerBase
{
    private readonly IVerblijfRepository _verblijfRepository;
    private readonly ILogger<VerblijfController> _logger;

    public VerblijfController(
        IVerblijfRepository verblijfRepository,
        ILogger<VerblijfController> logger)
    {
        _verblijfRepository = verblijfRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Verblijf>>> GetAlle()
    {
        _logger.LogInformation("GET /verblijven");

        return Ok(await _verblijfRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Verblijf>> GetById(int id)
    {
        _logger.LogInformation("GET /verblijven/{Id}", id);

        Verblijf? verblijf = await _verblijfRepository.GetByIdAsync(id);

        if (verblijf == null)
        {
            return NietGevonden(id);
        }

        return Ok(verblijf);
    }

    [HttpGet("{id}/dieren")]
    public async Task<ActionResult<List<Dier>>> GetDieren(int id)
    {
        _logger.LogInformation("GET /verblijven/{Id}/dieren", id);

        return Ok(await _verblijfRepository.GetDierenAsync(id));
    }

    [HttpGet("{id}/aantal")]
    public async Task<ActionResult> GetAantal(int id)
    {
        _logger.LogInformation("GET /verblijven/{Id}/aantal", id);

        int count = await _verblijfRepository.CountDierenAsync(id);

        return Ok(new { count });
    }

    [HttpPost]
    public async Task<ActionResult<Verblijf>> VoegToe(Verblijf verblijf)
    {
        _logger.LogInformation("POST /verblijven");

        if (string.IsNullOrWhiteSpace(verblijf.Naam))
        {
            return Geweigerd("Een verblijf moet een naam hebben.");
        }

        Verblijf nieuw = await _verblijfRepository.CreateAsync(verblijf);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /verblijven/{Id}", id);

        if (await _verblijfRepository.GetByIdAsync(id) == null)
        {
            _logger.LogError("Geen verblijf om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (await _verblijfRepository.HeeftDierenAsync(id))
        {
            return Geweigerd("Dit verblijf is niet leeg.");
        }

        await _verblijfRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen verblijf met Id {Id}", id);
        return NotFound();
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }
}
