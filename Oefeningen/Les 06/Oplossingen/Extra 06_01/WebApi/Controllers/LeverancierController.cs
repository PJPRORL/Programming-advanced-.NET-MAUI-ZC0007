using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeverancierController : ControllerBase
{
    private readonly ILeverancierRepository _leverancierRepository;
    private readonly ILogger<LeverancierController> _logger;

    public LeverancierController(
        ILeverancierRepository leverancierRepository,
        ILogger<LeverancierController> logger)
    {
        _leverancierRepository = leverancierRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Leverancier>>> GetAlle()
    {
        _logger.LogInformation("GET api/leverancier");

        return Ok(await _leverancierRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Leverancier>> GetById(int id)
    {
        _logger.LogInformation("GET api/leverancier/{Id}", id);

        Leverancier? leverancier = await _leverancierRepository.GetByIdAsync(id);

        if (leverancier == null)
        {
            return NietGevonden(id);
        }

        return Ok(leverancier);
    }

    [HttpGet("{id}/artikelen")]
    public async Task<ActionResult<List<Artikel>>> GetArtikelen(int id)
    {
        _logger.LogInformation("GET api/leverancier/{Id}/artikelen", id);

        if (await _leverancierRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        return Ok(await _leverancierRepository.GetArtikelenAsync(id));
    }

    [HttpGet("{id}/artikelen/tellen")]
    public async Task<ActionResult> CountArtikelen(int id)
    {
        _logger.LogInformation("GET api/leverancier/{Id}/artikelen/tellen", id);

        if (await _leverancierRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        int count = await _leverancierRepository.CountArtikelenAsync(id);

        return Ok(new { count });
    }

    [HttpPost]
    public async Task<ActionResult<Leverancier>> VoegToe(Leverancier leverancier)
    {
        _logger.LogInformation("POST api/leverancier");

        if (string.IsNullOrWhiteSpace(leverancier.Naam))
        {
            return Geweigerd("Een leverancier moet een naam hebben.");
        }

        Leverancier nieuw = await _leverancierRepository.CreateAsync(leverancier);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/leverancier/{Id}", id);

        if (await _leverancierRepository.GetByIdAsync(id) == null)
        {
            _logger.LogError("Geen leverancier om te verwijderen met Id {Id}", id);
            return NotFound($"We vonden geen leverancier met Id {id}.");
        }

        // eerst kijken: anders weigert de database, en krijgt de client een 500
        if (await _leverancierRepository.HeeftArtikelenAsync(id))
        {
            return Geweigerd("Deze leverancier levert nog artikelen.");
        }

        await _leverancierRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen leverancier met Id {Id}", id);
        return NotFound($"We vonden geen leverancier met Id {id}.");
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }
}
