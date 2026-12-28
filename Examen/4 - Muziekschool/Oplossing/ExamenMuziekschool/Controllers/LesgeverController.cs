using Microsoft.AspNetCore.Mvc;
using ExamenMuziekschool.Models;
using ExamenMuziekschool.Repositories;

namespace ExamenMuziekschool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LesgeverController : ControllerBase
{
    private readonly ILesgeverRepository _lesgeverRepository;
    private readonly ILogger<LesgeverController> _logger;

    public LesgeverController(
        ILesgeverRepository lesgeverRepository,
        ILogger<LesgeverController> logger)
    {
        _lesgeverRepository = lesgeverRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Lesgever>>> GetAlle()
    {
        _logger.LogInformation("GET api/Lesgever");

        return Ok(await _lesgeverRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Lesgever>> GetById(int id)
    {
        _logger.LogInformation("GET api/Lesgever/{Id}", id);

        Lesgever? lesgever = await _lesgeverRepository.GetByIdAsync(id);

        if (lesgever == null)
        {
            return NietGevonden(id);
        }

        return Ok(lesgever);
    }

    [HttpPost]
    public async Task<ActionResult<Lesgever>> VoegToe(Lesgever lesgever)
    {
        _logger.LogInformation("POST api/Lesgever");

        Lesgever nieuw = await _lesgeverRepository.CreateAsync(lesgever);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Lesgever lesgever)
    {
        _logger.LogInformation("PUT api/Lesgever/{Id}", id);

        if (await _lesgeverRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _lesgeverRepository.UpdateAsync(id, lesgever);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Lesgever/{Id}", id);

        if (await _lesgeverRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _lesgeverRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen lesgever met Id {Id}", id);
        return NotFound($"We vonden geen lesgever met Id {id}.");
    }
}
