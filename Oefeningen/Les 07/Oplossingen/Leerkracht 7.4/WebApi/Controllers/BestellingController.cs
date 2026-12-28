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

    [HttpGet("klant/{klantId}")]
    public async Task<ActionResult<List<Bestelling>>> GetPerKlant(int klantId)
    {
        _logger.LogInformation("GET /api/bestellingen/klant/{KlantId}", klantId);

        return Ok(await _uow.BestellingRepository.GetBestellingenByKlantAsync(klantId));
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

        // 2. de bestelling neemt haar lijnen mee: één SaveChangesAsync, alles of niets
        bestelling.Id = 0;
        _uow.BestellingRepository.Add(bestelling);
        await _uow.SaveChangesAsync();

        _logger.LogInformation("Bestelling aangemaakt met Id {Id}", bestelling.Id);

        // elke lijn kent nu haar bestelling, en die kent haar lijnen: dat is een kring
        foreach (OrderLijn lijn in bestelling.OrderLijnen)
        {
            lijn.Bestelling = null;
        }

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

        // bestaand wordt al gevolgd: de waarde overnemen volstaat
        bestaand.KlantId = bestelling.KlantId;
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

        // Restrict: eerst de lijnen, dan de bestelling. Alles in één SaveChangesAsync
        foreach (OrderLijn lijn in (await _uow.OrderLijnRepository.GetAllAsync()).Where(l => l.BestellingId == id))
        {
            _uow.OrderLijnRepository.Delete(lijn);
        }

        _uow.BestellingRepository.Delete(bestelling);
        await _uow.SaveChangesAsync();

        return NoContent();
    }
}
