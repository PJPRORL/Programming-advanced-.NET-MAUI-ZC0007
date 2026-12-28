using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/bestellingen")]
public class BestellingController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<BestellingController> _logger;

    public BestellingController(IUnitOfWork uow, ILogger<BestellingController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Bestelling>>> GetAlle()
    {
        _logger.LogInformation("GET /api/bestellingen");

        return Ok((await _uow.BestellingRepository.GetAllAsync()).OrderBy(b => b.Id));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bestelling>> GetById(int id)
    {
        _logger.LogInformation("GET /api/bestellingen/{Id}", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetByIdAsync(id);

        if (bestelling == null)
        {
            _logger.LogWarning("Geen bestelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(bestelling);
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<Bestelling>> GetMetKlant(int id)
    {
        _logger.LogInformation("GET /api/bestellingen/{Id}/details", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetBestellingMetKlantAsync(id);

        if (bestelling == null)
        {
            _logger.LogWarning("Geen bestelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(bestelling);
    }

    [HttpGet("{id}/volledig")]
    public async Task<ActionResult<Bestelling>> GetVolledig(int id)
    {
        _logger.LogInformation("GET /api/bestellingen/{Id}/volledig", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetBestellingMetDetailsAsync(id);

        if (bestelling == null)
        {
            _logger.LogWarning("Geen bestelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(bestelling);
    }

    [HttpGet("klant/{klantId}")]
    public async Task<ActionResult<List<Bestelling>>> GetPerKlant(int klantId)
    {
        _logger.LogInformation("GET /api/bestellingen/klant/{KlantId}", klantId);

        Klant? klant = await _uow.KlantRepository.GetKlantMetBestellingenAsync(klantId);

        if (klant == null)
        {
            _logger.LogWarning("Geen klant met Id {Id}", klantId);
            return NotFound();
        }

        // de klant bestaat, maar heeft misschien nog niets besteld: dan is dit een lege lijst
        return Ok(klant.Bestellingen);
    }

    [HttpPost]
    public async Task<ActionResult<Bestelling>> VoegToe(Bestelling bestelling)
    {
        // 1. eerst alles controleren
        if (!await _uow.KlantRepository.ExistsAsync(bestelling.KlantId))
        {
            _logger.LogWarning("Geen klant met Id {Id}", bestelling.KlantId);
            return NotFound();
        }

        bestelling.OrderLijnen ??= new List<OrderLijn>();

        foreach (OrderLijn lijn in bestelling.OrderLijnen)
        {
            if (!await _uow.ProductRepository.ExistsAsync(lijn.ProductId))
            {
                _logger.LogWarning("Geen product met Id {Id}", lijn.ProductId);
                return NotFound();
            }

            lijn.Id = 0;
        }

        // 2. alles in één keer bewaren
        bestelling.Id = 0;
        _uow.BestellingRepository.Add(bestelling);
        await _uow.SaveChangesAsync();

        _logger.LogInformation("Bestelling aangemaakt met Id {Id}", bestelling.Id);

        return CreatedAtAction(nameof(GetById), new { id = bestelling.Id }, bestelling);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Bestelling bestelling)
    {
        _logger.LogInformation("PUT /api/bestellingen/{Id}", id);

        Bestelling? bestaand = await _uow.BestellingRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen bestelling met Id {Id}", id);
            return NotFound();
        }

        if (!await _uow.KlantRepository.ExistsAsync(bestelling.KlantId))
        {
            _logger.LogWarning("Geen klant met Id {Id}", bestelling.KlantId);
            return NotFound();
        }

        if (bestelling.KlantId != bestaand.KlantId)
        {
            return BadRequest("De ID in de URL komt niet overeen met het ID in de data.");
        }

        // bestaand wordt al gevolgd: de waarde overnemen volstaat
        bestaand.BestelDatum = bestelling.BestelDatum;
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /api/bestellingen/{Id}", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetByIdAsync(id);

        if (bestelling == null)
        {
            _logger.LogError("Geen bestelling om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        // Cascade: de database verwijdert de orderlijnen mee
        _uow.BestellingRepository.Delete(bestelling);
        await _uow.SaveChangesAsync();

        return NoContent();
    }
}
