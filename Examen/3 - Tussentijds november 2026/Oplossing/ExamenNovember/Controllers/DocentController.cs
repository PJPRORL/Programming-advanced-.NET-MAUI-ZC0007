using Microsoft.AspNetCore.Mvc;
using ExamenNovember.Models;
using ExamenNovember.Repositories;

namespace ExamenNovember.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocentController : ControllerBase
{
    private readonly IDocentRepository _docentRepository;
    private readonly ILogger<DocentController> _logger;

    public DocentController(IDocentRepository docentRepository, ILogger<DocentController> logger)
    {
        _docentRepository = docentRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Docent>>> GetAlle()
    {
        _logger.LogInformation("GET api/Docent");

        return Ok(await _docentRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Docent>> GetById(int id)
    {
        _logger.LogInformation("GET api/Docent/{Id}", id);

        Docent? docent = await _docentRepository.GetByIdAsync(id);

        if (docent == null)
        {
            return NietGevonden(id);
        }

        return Ok(docent);
    }

    [HttpPost]
    public async Task<ActionResult<Docent>> VoegToe(Docent docent)
    {
        _logger.LogInformation("POST api/Docent");

        Docent nieuw = await _docentRepository.CreateAsync(docent);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Docent docent)
    {
        _logger.LogInformation("PUT api/Docent/{Id}", id);

        if (await _docentRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _docentRepository.UpdateAsync(id, docent);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Docent/{Id}", id);

        if (await _docentRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _docentRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen docent met Id {Id}", id);
        return NotFound($"We vonden geen docent met Id {id}.");
    }
}
