using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("herstellingen")]
public class HerstellingController : ControllerBase
{
    private readonly IHerstellingRepository _herstellingRepository;
    private readonly ILogger<HerstellingController> _logger;

    public HerstellingController(IHerstellingRepository herstellingRepository, ILogger<HerstellingController> logger)
    {
        _herstellingRepository = herstellingRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Herstelling>>> GetHerstellingen()
    {
        _logger.LogInformation("GET /herstellingen");

        return Ok(await _herstellingRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Herstelling>> GetHerstelling(int id)
    {
        _logger.LogInformation("GET /herstellingen/{Id}", id);

        Herstelling? herstelling = await _herstellingRepository.GetByIdAsync(id);

        if (herstelling == null)
        {
            _logger.LogWarning("Geen herstelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(herstelling);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<Herstelling>>> GetByStatus(string status)
    {
        _logger.LogInformation("GET /herstellingen/status/{Status}", status);

        return Ok(await _herstellingRepository.GetByStatusAsync(status));
    }

    [HttpGet("sorteren/kostprijs")]
    public async Task<ActionResult<List<Herstelling>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET /herstellingen/sorteren/kostprijs, descending: {Descending}", descending);

        return Ok(await _herstellingRepository.GetSortedByKostprijsAsync(descending));
    }

    [HttpGet("duurder/{bedrag}")]
    public async Task<ActionResult<List<Herstelling>>> GetDuurderDan(double bedrag)
    {
        _logger.LogInformation("GET /herstellingen/duurder/{Bedrag}", bedrag);

        return Ok(await _herstellingRepository.GetDuurderDanAsync(bedrag));
    }

    [HttpGet("toestellen")]
    public async Task<ActionResult<List<string>>> GetToestellen()
    {
        _logger.LogInformation("GET /herstellingen/toestellen");

        return Ok(await _herstellingRepository.GetToestellenAsync());
    }

    [HttpGet("omzet")]
    public async Task<ActionResult> GetOmzet()
    {
        _logger.LogInformation("GET /herstellingen/omzet");

        double omzet = await _herstellingRepository.GetOmzetAsync();

        return Ok(new { omzet });
    }

    [HttpGet("gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET /herstellingen/gemiddelde");

        double gemiddelde = await _herstellingRepository.GetGemiddeldeKostprijsAsync();

        return Ok(new { gemiddelde });
    }

    [HttpGet("gemiddelde/status/{status}")]
    public async Task<ActionResult> GetGemiddeldePerStatus(string status)
    {
        _logger.LogInformation("GET /herstellingen/gemiddelde/status/{Status}", status);

        double gemiddelde = await _herstellingRepository.GetGemiddeldeKostprijsByStatusAsync(status);

        return Ok(new { gemiddelde });
    }

    [HttpGet("grenzen")]
    public async Task<ActionResult> GetGrenzen()
    {
        _logger.LogInformation("GET /herstellingen/grenzen");

        return Ok(new
        {
            laagste = await _herstellingRepository.GetLaagsteKostprijsAsync(),
            hoogste = await _herstellingRepository.GetHoogsteKostprijsAsync()
        });
    }

    [HttpGet("tellen/status/{status}")]
    public async Task<ActionResult> CountPerStatus(string status)
    {
        _logger.LogInformation("GET /herstellingen/tellen/status/{Status}", status);

        int count = await _herstellingRepository.CountByStatusAsync(status);

        return Ok(new { count });
    }

    [HttpGet("exists/status/{status}")]
    public async Task<ActionResult> ExistsStatus(string status)
    {
        _logger.LogInformation("GET /herstellingen/exists/status/{Status}", status);

        bool exists = await _herstellingRepository.HasAnyWithStatusAsync(status);

        return Ok(new { exists });
    }

    [HttpGet("technieker/{techniekerId}")]
    public async Task<ActionResult<List<Herstelling>>> GetPerTechnieker(int techniekerId)
    {
        _logger.LogInformation("GET /herstellingen/technieker/{TechniekerId}", techniekerId);

        return Ok(await _herstellingRepository.GetByTechniekerIdAsync(techniekerId));
    }

    [HttpGet("{id}/onderdelen")]
    public async Task<ActionResult<List<HerstelOnderdeel>>> GetOnderdelen(int id)
    {
        _logger.LogInformation("GET /herstellingen/{Id}/onderdelen", id);

        return Ok(await _herstellingRepository.GetHerstelOnderdelenAsync(id));
    }

    [HttpGet("{id}/prijs")]
    public async Task<ActionResult> GetPrijs(int id)
    {
        _logger.LogInformation("GET /herstellingen/{Id}/prijs", id);

        double totaalPrijs = await _herstellingRepository.GetTotaalPrijsAsync(id);

        return Ok(new { totaalPrijs });
    }

    [HttpPost]
    public async Task<ActionResult<Herstelling>> PostHerstelling(Herstelling herstelling)
    {
        if (!await _herstellingRepository.TechniekerBestaatAsync(herstelling.TechniekerId))
        {
            _logger.LogWarning("Geen technieker met Id {Id}", herstelling.TechniekerId);
            return BadRequest();
        }

        Herstelling nieuw = await _herstellingRepository.CreateAsync(herstelling);

        _logger.LogInformation("Herstelling aangemaakt met Id {Id}", nieuw.Id);

        return CreatedAtAction(nameof(GetHerstelling), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> PutHerstelling(int id, Herstelling herstelling)
    {
        _logger.LogInformation("PUT /herstellingen/{Id}", id);

        Herstelling? bestaand = await _herstellingRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen herstelling met Id {Id}", id);
            return NotFound();
        }

        if (!await _herstellingRepository.TechniekerBestaatAsync(herstelling.TechniekerId))
        {
            _logger.LogWarning("Geen technieker met Id {Id}", herstelling.TechniekerId);
            return BadRequest();
        }

        await _herstellingRepository.UpdateAsync(id, herstelling);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteHerstelling(int id)
    {
        _logger.LogInformation("DELETE /herstellingen/{Id}", id);

        Herstelling? bestaand = await _herstellingRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogError("Geen herstelling om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (await _herstellingRepository.HeeftOnderdelenAsync(id))
        {
            _logger.LogWarning("Herstelling {Id} heeft nog onderdelen", id);
            return BadRequest();
        }

        await _herstellingRepository.DeleteAsync(id);

        return NoContent();
    }
}
