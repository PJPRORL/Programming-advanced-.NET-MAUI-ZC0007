using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/fietsen")]
public class FietsController : ControllerBase
{
    private readonly IGenericRepository<Fiets> _fietsRepository;
    private readonly FietsCatalogusContext _context;
    private readonly ILogger<FietsController> _logger;

    public FietsController(
        IGenericRepository<Fiets> fietsRepository,
        FietsCatalogusContext context,
        ILogger<FietsController> logger)
    {
        _fietsRepository = fietsRepository;
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Fiets>>> GetAlle()
    {
        _logger.LogInformation("GET /api/fietsen");

        // GetAllAsync belooft geen volgorde
        return Ok((await _fietsRepository.GetAllAsync()).OrderBy(f => f.Id));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Fiets>> GetById(int id)
    {
        _logger.LogInformation("GET /api/fietsen/{Id}", id);

        Fiets? fiets = await _fietsRepository.GetByIdAsync(id);

        if (fiets == null)
        {
            _logger.LogWarning("Geen fiets met Id {Id}", id);
            return NotFound();
        }

        return Ok(fiets);
    }

    [HttpPost]
    public async Task<ActionResult<Fiets>> VoegToe(Fiets fiets)
    {
        fiets.Id = 0;

        // Add praat niet met de database: dat doet SaveChangesAsync
        _fietsRepository.Add(fiets);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Fiets aangemaakt met Id {Id}", fiets.Id);

        return CreatedAtAction(nameof(GetById), new { id = fiets.Id }, fiets);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Fiets fiets)
    {
        _logger.LogInformation("PUT /api/fietsen/{Id}", id);

        // enkel kijken of ze bestaat: het object zelf halen we niet op
        if (!await _fietsRepository.ExistsAsync(id))
        {
            _logger.LogWarning("Geen fiets met Id {Id}", id);
            return NotFound();
        }

        fiets.Id = id;
        _fietsRepository.Update(fiets);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /api/fietsen/{Id}", id);

        Fiets? fiets = await _fietsRepository.GetByIdAsync(id);

        if (fiets == null)
        {
            _logger.LogError("Geen fiets om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        _fietsRepository.Delete(fiets);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
