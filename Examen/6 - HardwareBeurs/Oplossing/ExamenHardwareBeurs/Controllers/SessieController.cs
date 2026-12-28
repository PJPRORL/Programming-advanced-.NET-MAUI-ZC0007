using Microsoft.AspNetCore.Mvc;
using ExamenHardwareBeurs.Models;
using ExamenHardwareBeurs.Repositories;

namespace ExamenHardwareBeurs.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessieController : ControllerBase
{
    private readonly ISessieRepository _sessieRepository;
    private readonly ILogger<SessieController> _logger;

    public SessieController(ISessieRepository sessieRepository, ILogger<SessieController> logger)
    {
        _sessieRepository = sessieRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Sessie>>> GetAlle()
    {
        _logger.LogInformation("GET api/Sessie");

        return Ok(await _sessieRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Sessie>> GetById(int id)
    {
        _logger.LogInformation("GET api/Sessie/{Id}", id);

        Sessie? sessie = await _sessieRepository.GetByIdAsync(id);

        if (sessie == null)
        {
            return NietGevonden(id);
        }

        return Ok(sessie);
    }

    [HttpPost]
    public async Task<ActionResult<Sessie>> VoegToe(Sessie sessie)
    {
        _logger.LogInformation("POST api/Sessie");

        Sessie nieuw = await _sessieRepository.CreateAsync(sessie);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Sessie sessie)
    {
        _logger.LogInformation("PUT api/Sessie/{Id}", id);

        if (await _sessieRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _sessieRepository.UpdateAsync(id, sessie);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Sessie/{Id}", id);

        if (await _sessieRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        // eerst kijken: anders weigert de database, en krijgt de client een 500
        if (await _sessieRepository.HeeftBezoekersAsync(id))
        {
            _logger.LogWarning("Sessie {Id} heeft nog bezoekers", id);
            return BadRequest($"Sessie {id} heeft nog bezoekers en kan niet verwijderd worden.");
        }

        await _sessieRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen sessie met Id {Id}", id);
        return NotFound($"We vonden geen sessie met Id {id}.");
    }
}
