using Microsoft.AspNetCore.Mvc;
using ExamenKookatelier.Models;
using ExamenKookatelier.Repositories;

namespace ExamenKookatelier.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeelnemerController : ControllerBase
{
    private readonly IDeelnemerRepository _deelnemerRepository;
    private readonly IWorkshopRepository _workshopRepository;
    private readonly ILogger<DeelnemerController> _logger;

    public DeelnemerController(
        IDeelnemerRepository deelnemerRepository,
        IWorkshopRepository workshopRepository,
        ILogger<DeelnemerController> logger)
    {
        _deelnemerRepository = deelnemerRepository;
        _workshopRepository = workshopRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Deelnemer>>> GetAlle()
    {
        _logger.LogInformation("GET api/Deelnemer");

        return Ok(await _deelnemerRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Deelnemer>> GetById(int id)
    {
        _logger.LogInformation("GET api/Deelnemer/{Id}", id);

        Deelnemer? deelnemer = await _deelnemerRepository.GetByIdAsync(id);

        if (deelnemer == null)
        {
            return NietGevonden(id);
        }

        return Ok(deelnemer);
    }

    [HttpGet("naam/{naam}")]
    public async Task<ActionResult<List<Deelnemer>>> GetByNaam(string naam)
    {
        _logger.LogInformation("GET api/Deelnemer/naam/{Naam}", naam);

        return Ok(await _deelnemerRepository.GetByNaamAsync(naam));
    }

    [HttpPost]
    public async Task<ActionResult<Deelnemer>> VoegToe(Deelnemer deelnemer)
    {
        _logger.LogInformation("POST api/Deelnemer");

        if (await _workshopRepository.GetByIdAsync(deelnemer.WorkshopId) == null)
        {
            _logger.LogWarning("Geen workshop met Id {Id}", deelnemer.WorkshopId);
            return BadRequest($"We vonden geen workshop met Id {deelnemer.WorkshopId}.");
        }

        Deelnemer nieuw = await _deelnemerRepository.CreateAsync(deelnemer);

        // we haalden de workshop net op, en EF Core hing ze eraan: dat hoort niet in het antwoord
        nieuw.Workshop = null;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Deelnemer deelnemer)
    {
        _logger.LogInformation("PUT api/Deelnemer/{Id}", id);

        if (await _deelnemerRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        if (await _workshopRepository.GetByIdAsync(deelnemer.WorkshopId) == null)
        {
            _logger.LogWarning("Geen workshop met Id {Id}", deelnemer.WorkshopId);
            return BadRequest($"We vonden geen workshop met Id {deelnemer.WorkshopId}.");
        }

        await _deelnemerRepository.UpdateAsync(id, deelnemer);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Deelnemer/{Id}", id);

        if (await _deelnemerRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _deelnemerRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen deelnemer met Id {Id}", id);
        return NotFound($"We vonden geen deelnemer met Id {id}.");
    }
}
