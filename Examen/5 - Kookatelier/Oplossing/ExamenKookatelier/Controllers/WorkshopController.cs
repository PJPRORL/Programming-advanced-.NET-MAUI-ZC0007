using Microsoft.AspNetCore.Mvc;
using ExamenKookatelier.Models;
using ExamenKookatelier.Repositories;

namespace ExamenKookatelier.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkshopController : ControllerBase
{
    private readonly IWorkshopRepository _workshopRepository;
    private readonly ILogger<WorkshopController> _logger;

    public WorkshopController(
        IWorkshopRepository workshopRepository,
        ILogger<WorkshopController> logger)
    {
        _workshopRepository = workshopRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Workshop>>> GetAlle()
    {
        _logger.LogInformation("GET api/Workshop");

        return Ok(await _workshopRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Workshop>> GetById(int id)
    {
        _logger.LogInformation("GET api/Workshop/{Id}", id);

        Workshop? workshop = await _workshopRepository.GetByIdAsync(id);

        if (workshop == null)
        {
            return NietGevonden(id);
        }

        return Ok(workshop);
    }

    [HttpPost]
    public async Task<ActionResult<Workshop>> VoegToe(Workshop workshop)
    {
        _logger.LogInformation("POST api/Workshop");

        Workshop nieuw = await _workshopRepository.CreateAsync(workshop);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Workshop workshop)
    {
        _logger.LogInformation("PUT api/Workshop/{Id}", id);

        if (await _workshopRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _workshopRepository.UpdateAsync(id, workshop);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Workshop/{Id}", id);

        if (await _workshopRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        // eerst kijken: anders weigert de database, en krijgt de client een 500
        if (await _workshopRepository.HeeftDeelnemersAsync(id))
        {
            _logger.LogWarning("Workshop {Id} heeft nog deelnemers", id);
            return BadRequest($"Workshop {id} heeft nog deelnemers en kan niet verwijderd worden.");
        }

        await _workshopRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen workshop met Id {Id}", id);
        return NotFound($"We vonden geen workshop met Id {id}.");
    }
}
