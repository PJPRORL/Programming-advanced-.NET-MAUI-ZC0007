using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.HerstelOnderdelen;
using WebApi.DTOs.Herstellingen;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("herstellingen")]
public class HerstellingenController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<HerstellingenController> _logger;

    public HerstellingenController(IUnitOfWork uow, ILogger<HerstellingenController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<HerstellingDto>>> GetHerstellingen()
    {
        _logger.LogInformation("GET /herstellingen");

        return Ok((await _uow.HerstellingRepository.GetAllAsync()).OrderBy(x => x.KlantNaam).Adapt<List<HerstellingDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<HerstellingDto>> GetHerstelling(int id)
    {
        _logger.LogInformation("GET /herstellingen/{Id}", id);

        Herstelling? herstelling = await _uow.HerstellingRepository.GetByIdAsync(id);

        if (herstelling == null)
        {
            _logger.LogWarning("Geen herstelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(herstelling.Adapt<HerstellingDto>());
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<HerstellingDto>>> GetByStatus(string status)
    {
        _logger.LogInformation("GET /herstellingen/status/{Status}", status);

        return Ok((await _uow.HerstellingRepository.GetByStatusAsync(status)).Adapt<List<HerstellingDto>>());
    }

    [HttpGet("sorteren/kostprijs")]
    public async Task<ActionResult<List<HerstellingDto>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET /herstellingen/sorteren/kostprijs, descending: {Descending}", descending);

        return Ok((await _uow.HerstellingRepository.GetSortedByKostprijsAsync(descending)).Adapt<List<HerstellingDto>>());
    }

    [HttpGet("duurder/{bedrag}")]
    public async Task<ActionResult<List<HerstellingDto>>> GetDuurderDan(double bedrag)
    {
        _logger.LogInformation("GET /herstellingen/duurder/{Bedrag}", bedrag);

        return Ok((await _uow.HerstellingRepository.GetDuurderDanAsync(bedrag)).Adapt<List<HerstellingDto>>());
    }

    [HttpGet("toestellen")]
    public async Task<ActionResult<List<string>>> GetToestellen()
    {
        _logger.LogInformation("GET /herstellingen/toestellen");

        return Ok(await _uow.HerstellingRepository.GetToestellenAsync());
    }

    [HttpGet("omzet")]
    public async Task<ActionResult> GetOmzet()
    {
        _logger.LogInformation("GET /herstellingen/omzet");

        double omzet = await _uow.HerstellingRepository.GetOmzetAsync();

        return Ok(new { omzet });
    }

    [HttpGet("gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET /herstellingen/gemiddelde");

        double gemiddelde = await _uow.HerstellingRepository.GetGemiddeldeKostprijsAsync();

        return Ok(new { gemiddelde });
    }

    [HttpGet("gemiddelde/status/{status}")]
    public async Task<ActionResult> GetGemiddeldePerStatus(string status)
    {
        _logger.LogInformation("GET /herstellingen/gemiddelde/status/{Status}", status);

        double gemiddelde = await _uow.HerstellingRepository.GetGemiddeldeKostprijsByStatusAsync(status);

        return Ok(new { gemiddelde });
    }

    [HttpGet("grenzen")]
    public async Task<ActionResult> GetGrenzen()
    {
        _logger.LogInformation("GET /herstellingen/grenzen");

        return Ok(new
        {
            laagste = await _uow.HerstellingRepository.GetLaagsteKostprijsAsync(),
            hoogste = await _uow.HerstellingRepository.GetHoogsteKostprijsAsync()
        });
    }

    [HttpGet("tellen/status/{status}")]
    public async Task<ActionResult> CountPerStatus(string status)
    {
        _logger.LogInformation("GET /herstellingen/tellen/status/{Status}", status);

        int count = await _uow.HerstellingRepository.CountByStatusAsync(status);

        return Ok(new { count });
    }

    [HttpGet("exists/status/{status}")]
    public async Task<ActionResult> ExistsStatus(string status)
    {
        _logger.LogInformation("GET /herstellingen/exists/status/{Status}", status);

        bool exists = await _uow.HerstellingRepository.HasAnyWithStatusAsync(status);

        return Ok(new { exists });
    }

    [HttpGet("technieker/{techniekerId}")]
    public async Task<ActionResult<List<HerstellingDto>>> GetPerTechnieker(int techniekerId)
    {
        _logger.LogInformation("GET /herstellingen/technieker/{TechniekerId}", techniekerId);

        return Ok((await _uow.HerstellingRepository.GetByTechniekerIdAsync(techniekerId)).Adapt<List<HerstellingDto>>());
    }

    [HttpGet("{id}/onderdelen")]
    public async Task<ActionResult<List<HerstelOnderdeelDto>>> GetOnderdelen(int id)
    {
        _logger.LogInformation("GET /herstellingen/{Id}/onderdelen", id);

        return Ok((await _uow.HerstellingRepository.GetHerstelOnderdelenAsync(id)).Adapt<List<HerstelOnderdeelDto>>());
    }

    [HttpGet("{id}/prijs")]
    public async Task<ActionResult> GetPrijs(int id)
    {
        _logger.LogInformation("GET /herstellingen/{Id}/prijs", id);

        double totaalPrijs = await _uow.HerstellingRepository.GetTotaalPrijsAsync(id);

        return Ok(new { totaalPrijs });
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<HerstellingDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET /herstellingen/{Id}/details", id);

        Herstelling? herstelling = await _uow.HerstellingRepository.GetHerstellingMetTechniekerAsync(id);

        if (herstelling == null)
        {
            _logger.LogWarning("Geen herstelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(herstelling.Adapt<HerstellingDetailsDto>());
    }

    [HttpGet("{id}/volledig")]
    public async Task<ActionResult<HerstellingOverzichtDto>> GetVolledig(int id)
    {
        _logger.LogInformation("GET /herstellingen/{Id}/volledig", id);

        Herstelling? herstelling = await _uow.HerstellingRepository.GetHerstellingMetDetailsAsync(id);

        if (herstelling == null)
        {
            _logger.LogWarning("Geen herstelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(herstelling.Adapt<HerstellingOverzichtDto>());
    }

    [HttpPost]
    public async Task<ActionResult<HerstellingDto>> PostHerstelling(HerstellingWriteDto dto)
    {
        _logger.LogInformation("POST /herstellingen");

        await ControleerTechniekerAsync(dto, 0);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Herstelling herstelling = dto.Adapt<Herstelling>();

        int[] ids = await _uow.HerstellingRepository.GetExistingIdsAsync();
        herstelling.Id = ids.DefaultIfEmpty().Max() + 1;
        herstelling.Status = "Ontvangen";

        _uow.HerstellingRepository.Add(herstelling);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetHerstelling), new { id = herstelling.Id }, herstelling.Adapt<HerstellingDto>());
    }

    [HttpPost("volledig")]
    public async Task<ActionResult<HerstellingDto>> PostVolledig(HerstellingVolledigDto dto)
    {
        _logger.LogInformation("POST /herstellingen/volledig");

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Herstelling herstelling = dto.Adapt<Herstelling>();

        // 1. alles controleren, vóór er iets verandert
        if (!await _uow.TechniekerRepository.ExistsAsync(herstelling.TechniekerId))
        {
            _logger.LogWarning("Geen technieker met Id {Id}", herstelling.TechniekerId);
            return BadRequest();
        }

        if (herstelling.HerstelOnderdelen == null || herstelling.HerstelOnderdelen.Count == 0)
        {
            _logger.LogWarning("Een volledige herstelling zonder onderdelen");
            return BadRequest();
        }

        // alle onderdelen in één query
        int[] onderdeelIds = await _uow.OnderdeelRepository.GetExistingIdsAsync();

        if (herstelling.HerstelOnderdelen.Any(x => !onderdeelIds.Contains(x.OnderdeelId)))
        {
            _logger.LogWarning("Minstens één onderdeel bestaat niet");
            return BadRequest();
        }

        if (herstelling.HerstelOnderdelen.Any(x => x.Aantal <= 0))
        {
            _logger.LogWarning("Een aantal moet groter zijn dan 0");
            return BadRequest();
        }

        // 2. de Ids: eerst de herstelling, dan elk herstelonderdeel
        int[] ids = await _uow.HerstellingRepository.GetExistingIdsAsync();
        herstelling.Id = ids.DefaultIfEmpty().Max() + 1;

        int[] lijnIds = await _uow.HerstelOnderdeelRepository.GetExistingIdsAsync();
        int lijnId = lijnIds.DefaultIfEmpty().Max();

        foreach (HerstelOnderdeel lijn in herstelling.HerstelOnderdelen)
        {
            lijnId++;
            lijn.Id = lijnId;
            lijn.HerstellingId = herstelling.Id;
        }

        // 3. de herstelling neemt haar onderdelen mee: één keer bewaren, alles of niets
        _uow.HerstellingRepository.Add(herstelling);
        await _uow.SaveChangesAsync();

        _logger.LogInformation("Herstelling aangemaakt met Id {Id}", herstelling.Id);

        return CreatedAtAction(nameof(GetHerstelling), new { id = herstelling.Id }, herstelling.Adapt<HerstellingDto>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> PutHerstelling(int id, HerstellingWriteDto dto)
    {
        _logger.LogInformation("PUT /herstellingen/{Id}", id);

        Herstelling? bestaand = await _uow.HerstellingRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen herstelling met Id {Id}", id);
            return NotFound();
        }

        // haar eigen technieker mag ze houden
        await ControleerTechniekerAsync(dto, bestaand.TechniekerId);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        // Status en Id staan niet in de DTO: Adapt raakt ze niet aan
        dto.Adapt(bestaand);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteHerstelling(int id)
    {
        _logger.LogInformation("DELETE /herstellingen/{Id}", id);

        Herstelling? bestaand = await _uow.HerstellingRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogError("Geen herstelling om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (await _uow.HerstellingRepository.HeeftOnderdelenAsync(id))
        {
            _logger.LogWarning("Herstelling {Id} heeft nog onderdelen", id);
            return BadRequest();
        }

        _uow.HerstellingRepository.Delete(bestaand);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id}/onderdelen")]
    public async Task<ActionResult<HerstelOnderdeelDto>> VoegOnderdeelToe(int id, HerstelOnderdeelWriteDto dto)
    {
        _logger.LogInformation("POST /herstellingen/{Id}/onderdelen", id);

        // 1. bestaat de herstelling? Anders 404, wat er ook in de body staat
        Herstelling? herstelling = await _uow.HerstellingRepository.GetByIdAsync(id);

        if (herstelling == null)
        {
            _logger.LogWarning("Geen herstelling met Id {Id}", id);
            return NotFound();
        }

        // 2. de eigen controles
        if (herstelling.Status == "Afgehaald")
        {
            ModelState.AddModelError("Herstelling", "Een afgehaald toestel krijgt geen onderdelen meer.");
        }

        Onderdeel? onderdeel = dto == null ? null : await _uow.OnderdeelRepository.GetByIdAsync(dto.OnderdeelId);

        if (dto != null && ModelState.IsValid && onderdeel == null)
        {
            ModelState.AddModelError(nameof(dto.OnderdeelId), $"We vonden geen onderdeel met Id {dto.OnderdeelId}.");
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        // 3. mappen en bewaren
        HerstelOnderdeel lijn = dto!.Adapt<HerstelOnderdeel>();

        int[] ids = await _uow.HerstelOnderdeelRepository.GetExistingIdsAsync();
        lijn.Id = ids.DefaultIfEmpty().Max() + 1;
        lijn.HerstellingId = id;

        // het onderdeel hangt eraan: zo kent de mapper de naam en de prijs
        lijn.Onderdeel = onderdeel;

        _uow.HerstelOnderdeelRepository.Add(lijn);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOnderdelen), new { id }, lijn.Adapt<HerstelOnderdeelDto>());
    }

    // huidigTechniekerId: wie de herstelling nu al heeft. Bij een nieuwe is dat 0
    private async Task ControleerTechniekerAsync(HerstellingWriteDto dto, int huidigTechniekerId)
    {
        // faalde een Data Annotation, dan zoeken we niets meer op
        if (!ModelState.IsValid || dto.TechniekerId == huidigTechniekerId)
        {
            return;
        }

        if (!await _uow.TechniekerRepository.ExistsAsync(dto.TechniekerId))
        {
            ModelState.AddModelError(nameof(dto.TechniekerId), $"We vonden geen technieker met Id {dto.TechniekerId}.");
        }
        else if (await _uow.HerstellingRepository.CountOpenByTechniekerAsync(dto.TechniekerId) >= 2)
        {
            ModelState.AddModelError(nameof(dto.TechniekerId), "Deze technieker heeft al twee openstaande herstellingen.");
        }
    }
}
