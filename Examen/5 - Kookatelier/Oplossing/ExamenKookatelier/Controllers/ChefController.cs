using Microsoft.AspNetCore.Mvc;
using ExamenKookatelier.Models;
using ExamenKookatelier.Repositories;

namespace ExamenKookatelier.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChefController : ControllerBase
{
    private readonly IChefRepository _chefRepository;
    private readonly ILogger<ChefController> _logger;

    public ChefController(IChefRepository chefRepository, ILogger<ChefController> logger)
    {
        _chefRepository = chefRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Chef>>> GetAlle()
    {
        _logger.LogInformation("GET api/Chef");

        return Ok(await _chefRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Chef>> GetById(int id)
    {
        _logger.LogInformation("GET api/Chef/{Id}", id);

        Chef? chef = await _chefRepository.GetByIdAsync(id);

        if (chef == null)
        {
            return NietGevonden(id);
        }

        return Ok(chef);
    }

    [HttpPost]
    public async Task<ActionResult<Chef>> VoegToe(Chef chef)
    {
        _logger.LogInformation("POST api/Chef");

        Chef nieuw = await _chefRepository.CreateAsync(chef);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Chef chef)
    {
        _logger.LogInformation("PUT api/Chef/{Id}", id);

        if (await _chefRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _chefRepository.UpdateAsync(id, chef);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Chef/{Id}", id);

        if (await _chefRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _chefRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen chef met Id {Id}", id);
        return NotFound($"We vonden geen chef met Id {id}.");
    }
}
