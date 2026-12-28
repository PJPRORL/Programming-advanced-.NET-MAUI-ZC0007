using Microsoft.AspNetCore.Mvc;
using ExamenHardwareBeurs.Models;
using ExamenHardwareBeurs.Repositories;

namespace ExamenHardwareBeurs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SprekerController : ControllerBase
{
    private readonly ISprekerRepository _sprekerRepository;
    private readonly ILogger<SprekerController> _logger;

    public SprekerController(
        ISprekerRepository sprekerRepository,
        ILogger<SprekerController> logger)
    {
        _sprekerRepository = sprekerRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Spreker>>> GetAlle()
    {
        _logger.LogInformation("GET api/Spreker");

        return Ok(await _sprekerRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Spreker>> GetById(int id)
    {
        _logger.LogInformation("GET api/Spreker/{Id}", id);

        Spreker? spreker = await _sprekerRepository.GetByIdAsync(id);

        if (spreker == null)
        {
            return NietGevonden(id);
        }

        return Ok(spreker);
    }

    [HttpPost]
    public async Task<ActionResult<Spreker>> VoegToe(Spreker spreker)
    {
        _logger.LogInformation("POST api/Spreker");

        Spreker nieuw = await _sprekerRepository.CreateAsync(spreker);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Spreker spreker)
    {
        _logger.LogInformation("PUT api/Spreker/{Id}", id);

        if (await _sprekerRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _sprekerRepository.UpdateAsync(id, spreker);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Spreker/{Id}", id);

        if (await _sprekerRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _sprekerRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen spreker met Id {Id}", id);
        return NotFound($"We vonden geen spreker met Id {id}.");
    }
}
