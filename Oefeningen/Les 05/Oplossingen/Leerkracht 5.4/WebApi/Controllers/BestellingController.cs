using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("bestellingen")]
public class BestellingController : ControllerBase
{
    private readonly IBestellingRepository _bestellingRepository;
    private readonly ILogger<BestellingController> _logger;

    public BestellingController(
        IBestellingRepository bestellingRepository,
        ILogger<BestellingController> logger)
    {
        _bestellingRepository = bestellingRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Bestelling>>> GetBestellingen()
    {
        _logger.LogInformation("GET /bestellingen");

        return Ok(await _bestellingRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bestelling>> GetBestelling(int id)
    {
        _logger.LogInformation("GET /bestellingen/{Id}", id);

        Bestelling? bestelling = await _bestellingRepository.GetByIdAsync(id);

        if (bestelling == null)
        {
            _logger.LogWarning("Geen bestelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(bestelling);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<Bestelling>>> GetByStatus(string status)
    {
        _logger.LogInformation("GET /bestellingen/status/{Status}", status);

        return Ok(await _bestellingRepository.GetByStatusAsync(status));
    }

    [HttpGet("tafel/{tafelnummer}")]
    public async Task<ActionResult<List<Bestelling>>> GetByTafel(int tafelnummer)
    {
        _logger.LogInformation("GET /bestellingen/tafel/{Tafelnummer}", tafelnummer);

        return Ok(await _bestellingRepository.GetByTafelAsync(tafelnummer));
    }

    // descending komt na het vraagteken. Laat de client het weg, dan is het false
    [HttpGet("sorteren/oprijs")]
    public async Task<ActionResult<List<Bestelling>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET /bestellingen/sorteren/oprijs, descending: {Descending}", descending);

        return Ok(await _bestellingRepository.GetSortedByTotaalPrijsAsync(descending));
    }

    [HttpGet("omzet")]
    public async Task<ActionResult> GetOmzet()
    {
        _logger.LogInformation("GET /bestellingen/omzet");

        double omzet = await _bestellingRepository.GetTotalRevenueAsync();

        return Ok(new { totalRevenue = omzet });
    }

    [HttpGet("gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET /bestellingen/gemiddelde");

        double gemiddelde = await _bestellingRepository.GetAverageOrderValueAsync();

        return Ok(new { averageOrderValue = gemiddelde });
    }

    [HttpGet("tellen/status/{status}")]
    public async Task<ActionResult> CountByStatus(string status)
    {
        _logger.LogInformation("GET /bestellingen/tellen/status/{Status}", status);

        int aantal = await _bestellingRepository.CountByStatusAsync(status);

        return Ok(new { count = aantal });
    }

    [HttpGet("exists/status/{status}")]
    public async Task<ActionResult> ExistsWithStatus(string status)
    {
        _logger.LogInformation("GET /bestellingen/exists/status/{Status}", status);

        bool bestaat = await _bestellingRepository.HasAnyOrderWithStatusAsync(status);

        return Ok(new { exists = bestaat });
    }

    [HttpPost]
    public async Task<ActionResult<Bestelling>> PostBestelling(Bestelling bestelling)
    {
        Bestelling nieuw = await _bestellingRepository.CreateAsync(bestelling);

        _logger.LogInformation("Bestelling aangemaakt met Id {Id}", nieuw.Id);

        return CreatedAtAction(nameof(GetBestelling), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> PutBestelling(int id, Bestelling bestelling)
    {
        _logger.LogInformation("PUT /bestellingen/{Id}", id);

        Bestelling? bestaand = await _bestellingRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen bestelling met Id {Id}", id);
            return NotFound();
        }

        await _bestellingRepository.UpdateAsync(id, bestelling);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteBestelling(int id)
    {
        _logger.LogInformation("DELETE /bestellingen/{Id}", id);

        Bestelling? bestaand = await _bestellingRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogError("Geen bestelling om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        await _bestellingRepository.DeleteAsync(id);

        return NoContent();
    }
}
