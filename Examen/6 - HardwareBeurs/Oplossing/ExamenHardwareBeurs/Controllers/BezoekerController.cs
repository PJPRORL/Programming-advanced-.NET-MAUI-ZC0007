using Microsoft.AspNetCore.Mvc;
using ExamenHardwareBeurs.Models;
using ExamenHardwareBeurs.Repositories;

namespace ExamenHardwareBeurs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BezoekerController : ControllerBase
{
    private readonly IBezoekerRepository _bezoekerRepository;
    private readonly ISessieRepository _sessieRepository;
    private readonly ILogger<BezoekerController> _logger;

    public BezoekerController(
        IBezoekerRepository bezoekerRepository,
        ISessieRepository sessieRepository,
        ILogger<BezoekerController> logger)
    {
        _bezoekerRepository = bezoekerRepository;
        _sessieRepository = sessieRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Bezoeker>>> GetAlle()
    {
        _logger.LogInformation("GET api/Bezoeker");

        return Ok(await _bezoekerRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bezoeker>> GetById(int id)
    {
        _logger.LogInformation("GET api/Bezoeker/{Id}", id);

        Bezoeker? bezoeker = await _bezoekerRepository.GetByIdAsync(id);

        if (bezoeker == null)
        {
            return NietGevonden(id);
        }

        return Ok(bezoeker);
    }

    [HttpGet("naam/{naam}")]
    public async Task<ActionResult<List<Bezoeker>>> GetByNaam(string naam)
    {
        _logger.LogInformation("GET api/Bezoeker/naam/{Naam}", naam);

        return Ok(await _bezoekerRepository.GetByNaamAsync(naam));
    }

    [HttpPost]
    public async Task<ActionResult<Bezoeker>> VoegToe(Bezoeker bezoeker)
    {
        _logger.LogInformation("POST api/Bezoeker");

        if (await _sessieRepository.GetByIdAsync(bezoeker.SessieId) == null)
        {
            _logger.LogWarning("Geen sessie met Id {Id}", bezoeker.SessieId);
            return BadRequest($"We vonden geen sessie met Id {bezoeker.SessieId}.");
        }

        Bezoeker nieuw = await _bezoekerRepository.CreateAsync(bezoeker);

        // we haalden de sessie net op, en EF Core hing ze eraan: dat hoort niet in het antwoord
        nieuw.Sessie = null;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Bezoeker bezoeker)
    {
        _logger.LogInformation("PUT api/Bezoeker/{Id}", id);

        if (await _bezoekerRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        if (await _sessieRepository.GetByIdAsync(bezoeker.SessieId) == null)
        {
            _logger.LogWarning("Geen sessie met Id {Id}", bezoeker.SessieId);
            return BadRequest($"We vonden geen sessie met Id {bezoeker.SessieId}.");
        }

        await _bezoekerRepository.UpdateAsync(id, bezoeker);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Bezoeker/{Id}", id);

        if (await _bezoekerRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _bezoekerRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen bezoeker met Id {Id}", id);
        return NotFound($"We vonden geen bezoeker met Id {id}.");
    }
}
