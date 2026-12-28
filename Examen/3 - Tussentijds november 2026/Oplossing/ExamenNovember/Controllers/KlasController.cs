using Microsoft.AspNetCore.Mvc;
using ExamenNovember.Models;
using ExamenNovember.Repositories;

namespace ExamenNovember.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KlasController : ControllerBase
{
    private readonly IKlasRepository _klasRepository;
    private readonly ILogger<KlasController> _logger;

    public KlasController(IKlasRepository klasRepository, ILogger<KlasController> logger)
    {
        _klasRepository = klasRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Klas>>> GetAlle()
    {
        _logger.LogInformation("GET api/Klas");

        return Ok(await _klasRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Klas>> GetById(int id)
    {
        _logger.LogInformation("GET api/Klas/{Id}", id);

        Klas? klas = await _klasRepository.GetByIdAsync(id);

        if (klas == null)
        {
            return NietGevonden(id);
        }

        return Ok(klas);
    }

    [HttpPost]
    public async Task<ActionResult<Klas>> VoegToe(Klas klas)
    {
        _logger.LogInformation("POST api/Klas");

        Klas nieuw = await _klasRepository.CreateAsync(klas);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Klas klas)
    {
        _logger.LogInformation("PUT api/Klas/{Id}", id);

        if (await _klasRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _klasRepository.UpdateAsync(id, klas);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Klas/{Id}", id);

        if (await _klasRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        // eerst kijken: anders weigert de database, en krijgt de client een 500
        if (await _klasRepository.HeeftStudentenAsync(id))
        {
            _logger.LogWarning("Klas {Id} heeft nog studenten", id);
            return BadRequest($"Klas {id} heeft nog studenten en kan niet verwijderd worden.");
        }

        await _klasRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen klas met Id {Id}", id);
        return NotFound($"We vonden geen klas met Id {id}.");
    }
}
