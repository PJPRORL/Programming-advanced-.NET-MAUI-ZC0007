using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("onderdelen")]
public class OnderdeelController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<OnderdeelController> _logger;

    public OnderdeelController(IUnitOfWork uow, ILogger<OnderdeelController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Onderdeel>>> GetOnderdelen()
    {
        _logger.LogInformation("GET /onderdelen");

        return Ok((await _uow.OnderdeelRepository.GetAllAsync()).OrderBy(x => x.Id));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Onderdeel>> GetOnderdeel(int id)
    {
        _logger.LogInformation("GET /onderdelen/{Id}", id);

        Onderdeel? onderdeel = await _uow.OnderdeelRepository.GetByIdAsync(id);

        if (onderdeel == null)
        {
            _logger.LogWarning("Geen onderdeel met Id {Id}", id);
            return NotFound();
        }

        return Ok(onderdeel);
    }

    [HttpPost]
    public async Task<ActionResult<Onderdeel>> PostOnderdeel(Onderdeel onderdeel)
    {
        _logger.LogInformation("POST /onderdelen");

        if (!IsGeldig(onderdeel))
        {
            _logger.LogWarning("Onderdeel geweigerd: geen naam, of geen geldige prijs");
            return BadRequest();
        }

        int[] ids = await _uow.OnderdeelRepository.GetExistingIdsAsync();
        onderdeel.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.OnderdeelRepository.Add(onderdeel);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOnderdeel), new { id = onderdeel.Id }, onderdeel);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> PutOnderdeel(int id, Onderdeel onderdeel)
    {
        _logger.LogInformation("PUT /onderdelen/{Id}", id);

        if (!await _uow.OnderdeelRepository.ExistsAsync(id))
        {
            _logger.LogWarning("Geen onderdeel met Id {Id}", id);
            return NotFound();
        }

        if (!IsGeldig(onderdeel))
        {
            _logger.LogWarning("Wijziging geweigerd: geen naam, of geen geldige prijs");
            return BadRequest();
        }

        onderdeel.Id = id;
        _uow.OnderdeelRepository.Update(onderdeel);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteOnderdeel(int id)
    {
        _logger.LogInformation("DELETE /onderdelen/{Id}", id);

        Onderdeel? onderdeel = await _uow.OnderdeelRepository.GetByIdAsync(id);

        if (onderdeel == null)
        {
            _logger.LogError("Geen onderdeel om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (await _uow.OnderdeelRepository.WordtGebruiktAsync(id))
        {
            _logger.LogWarning("Onderdeel {Id} zit nog in een herstelling", id);
            return BadRequest();
        }

        _uow.OnderdeelRepository.Delete(onderdeel);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    private static bool IsGeldig(Onderdeel onderdeel)
    {
        return !string.IsNullOrWhiteSpace(onderdeel.Naam) && onderdeel.Prijs > 0;
    }
}
