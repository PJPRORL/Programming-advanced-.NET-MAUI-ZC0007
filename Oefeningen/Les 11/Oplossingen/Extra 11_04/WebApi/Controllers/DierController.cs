using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Dieren;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("dieren")]
public class DierController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<DierController> _logger;

    public DierController(IUnitOfWork uow, ILogger<DierController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<DierDto>>> GetAlle()
    {
        _logger.LogInformation("GET /dieren");

        return Ok((await _uow.DierRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<DierDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DierDto>> GetById(int id)
    {
        _logger.LogInformation("GET /dieren/{Id}", id);

        Dier? dier = await _uow.DierRepository.GetByIdAsync(id);

        if (dier == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound();
        }

        return Ok(dier.Adapt<DierDto>());
    }

    [HttpGet("soort/{soort}")]
    public async Task<ActionResult<List<DierDto>>> GetPerSoort(string soort)
    {
        _logger.LogInformation("GET /dieren/soort/{Soort}", soort);

        return Ok((await _uow.DierRepository.GetBySoortAsync(soort)).Adapt<List<DierDto>>());
    }

    [HttpGet("jong")]
    public async Task<ActionResult<List<DierDto>>> GetJong()
    {
        _logger.LogInformation("GET /dieren/jong");

        return Ok((await _uow.DierRepository.GetJongAsync()).Adapt<List<DierDto>>());
    }

    [HttpGet("zoek/{tekst}")]
    public async Task<ActionResult<List<DierDto>>> Zoek(string tekst)
    {
        _logger.LogInformation("GET /dieren/zoek/{Tekst}", tekst);

        return Ok((await _uow.DierRepository.ZoekAsync(tekst)).Adapt<List<DierDto>>());
    }

    [HttpGet("fiche/{id}")]
    public async Task<ActionResult<DierFiche>> GetFiche(int id)
    {
        _logger.LogInformation("GET /dieren/fiche/{Id}", id);

        Dier? dier = await _uow.DierRepository.GetByIdAsync(id);

        if (dier == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound();
        }

        List<Dier> andere = (await _uow.DierRepository.GetBySoortAsync(dier.Soort))
            .Where(d => d.Id != dier.Id)
            .ToList();

        DierFiche fiche = new DierFiche
        {
            Dier = dier.Adapt<DierDto>(),
            IsJong = dier.LeeftijdInJaren < 2,
            AantalVanDezelfdeSoort = andere.Count,
            IsOudsteVanDeSoort = !andere.Any(d => d.LeeftijdInJaren > dier.LeeftijdInJaren)
        };

        return Ok(fiche);
    }

    [HttpGet("soorten")]
    public async Task<ActionResult<List<string>>> GetSoorten()
    {
        _logger.LogInformation("GET /dieren/soorten");

        return Ok(await _uow.DierRepository.GetSoortenAsync());
    }

    [HttpGet("sorteren/leeftijd")]
    public async Task<ActionResult<List<DierDto>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET /dieren/sorteren/leeftijd, descending: {Descending}", descending);

        return Ok((await _uow.DierRepository.GetSortedByLeeftijdAsync(descending)).Adapt<List<DierDto>>());
    }

    [HttpGet("tellen/soort/{soort}")]
    public async Task<ActionResult> CountPerSoort(string soort)
    {
        _logger.LogInformation("GET /dieren/tellen/soort/{Soort}", soort);

        int count = await _uow.DierRepository.CountBySoortAsync(soort);

        return Ok(new { count });
    }

    [HttpGet("exists/soort/{soort}")]
    public async Task<ActionResult> ExistsSoort(string soort)
    {
        _logger.LogInformation("GET /dieren/exists/soort/{Soort}", soort);

        bool exists = await _uow.DierRepository.HasAnyWithSoortAsync(soort);

        return Ok(new { exists });
    }

    [HttpGet("leeftijd/gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET /dieren/leeftijd/gemiddelde");

        double gemiddelde = await _uow.DierRepository.GetGemiddeldeLeeftijdAsync();

        return Ok(new { gemiddelde });
    }

    [HttpGet("leeftijd/gemiddelde/soort/{soort}")]
    public async Task<ActionResult> GetGemiddeldePerSoort(string soort)
    {
        _logger.LogInformation("GET /dieren/leeftijd/gemiddelde/soort/{Soort}", soort);

        double gemiddelde = await _uow.DierRepository.GetGemiddeldeLeeftijdBySoortAsync(soort);

        return Ok(new { gemiddelde });
    }

    [HttpGet("leeftijd/grenzen")]
    public async Task<ActionResult> GetGrenzen()
    {
        _logger.LogInformation("GET /dieren/leeftijd/grenzen");

        return Ok(new
        {
            jongste = await _uow.DierRepository.GetJongsteLeeftijdAsync(),
            oudste = await _uow.DierRepository.GetOudsteLeeftijdAsync()
        });
    }

    [HttpPut("{id}/verblijf/{verblijfId}")]
    public async Task<ActionResult> Verhuis(int id, int verblijfId)
    {
        _logger.LogInformation("PUT /dieren/{Id}/verblijf/{VerblijfId}", id, verblijfId);

        Dier? dier = await _uow.DierRepository.GetByIdAsync(id);

        if (dier == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound();
        }

        // hier halen we het verblijf wel op: we hebben zijn capaciteit nodig
        Verblijf? verblijf = await _uow.VerblijfRepository.GetByIdAsync(verblijfId);

        if (verblijf == null)
        {
            return Geweigerd($"We vonden geen verblijf met Id {verblijfId}.");
        }

        if (dier.VerblijfId == verblijfId)
        {
            return Geweigerd("Dit dier woont al in dit verblijf.");
        }

        if (await _uow.DierRepository.CountByVerblijfAsync(verblijfId) >= verblijf.Capaciteit)
        {
            return Geweigerd("Dit verblijf is vol.");
        }

        dier.VerblijfId = verblijfId;
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<DierDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET /dieren/{Id}/details", id);

        Dier? dier = await _uow.DierRepository.GetDierMetVerblijfAsync(id);

        if (dier == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound();
        }

        return Ok(dier.Adapt<DierDetailsDto>());
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }

    [HttpPost]
    public async Task<ActionResult<DierDto>> VoegToe(DierWriteDto dto)
    {
        _logger.LogInformation("POST /dieren");

        await ControleerVerblijfAsync(dto, 0);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Dier dier = dto.Adapt<Dier>();

        int[] ids = await _uow.DierRepository.GetExistingIdsAsync();
        dier.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.DierRepository.Add(dier);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = dier.Id }, dier.Adapt<DierDto>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, DierWriteDto dto)
    {
        _logger.LogInformation("PUT /dieren/{Id}", id);

        Dier? bestaand = await _uow.DierRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound();
        }

        await ControleerVerblijfAsync(dto, bestaand.VerblijfId);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        dto.Adapt(bestaand);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    // huidigVerblijfId: waar het dier nu al woont. Daar neemt het geen nieuwe plaats in
    private async Task ControleerVerblijfAsync(DierWriteDto dto, int huidigVerblijfId)
    {
        Verblijf? verblijf = await _uow.VerblijfRepository.GetByIdAsync(dto.VerblijfId);

        if (verblijf == null)
        {
            ModelState.AddModelError(nameof(dto.VerblijfId), $"We vonden geen verblijf met Id {dto.VerblijfId}.");
            return;
        }

        if (dto.VerblijfId != huidigVerblijfId && await _uow.DierRepository.CountByVerblijfAsync(dto.VerblijfId) >= verblijf.Capaciteit)
        {
            ModelState.AddModelError(nameof(dto.VerblijfId), "Dit verblijf is vol.");
        }
    }
}
