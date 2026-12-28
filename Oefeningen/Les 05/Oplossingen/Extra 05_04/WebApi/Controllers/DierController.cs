using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("dieren")]
public class DierController : ControllerBase
{
    private readonly IDierRepository _dierRepository;
    private readonly ILogger<DierController> _logger;

    public DierController(IDierRepository dierRepository, ILogger<DierController> logger)
    {
        _dierRepository = dierRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Dier>>> GetAlle()
    {
        _logger.LogInformation("GET /dieren");

        return Ok(await _dierRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Dier>> GetById(int id)
    {
        _logger.LogInformation("GET /dieren/{Id}", id);

        Dier? dier = await _dierRepository.GetByIdAsync(id);

        if (dier == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound();
        }

        return Ok(dier);
    }

    [HttpGet("soort/{soort}")]
    public async Task<ActionResult<List<Dier>>> GetPerSoort(string soort)
    {
        _logger.LogInformation("GET /dieren/soort/{Soort}", soort);

        return Ok(await _dierRepository.GetBySoortAsync(soort));
    }

    [HttpGet("jong")]
    public async Task<ActionResult<List<Dier>>> GetJong()
    {
        _logger.LogInformation("GET /dieren/jong");

        return Ok(await _dierRepository.GetJongAsync());
    }

    [HttpGet("zoek/{tekst}")]
    public async Task<ActionResult<List<Dier>>> Zoek(string tekst)
    {
        _logger.LogInformation("GET /dieren/zoek/{Tekst}", tekst);

        return Ok(await _dierRepository.ZoekAsync(tekst));
    }

    [HttpGet("fiche/{id}")]
    public async Task<ActionResult<DierFiche>> GetFiche(int id)
    {
        _logger.LogInformation("GET /dieren/fiche/{Id}", id);

        Dier? dier = await _dierRepository.GetByIdAsync(id);

        if (dier == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound();
        }

        List<Dier> andere = (await _dierRepository.GetBySoortAsync(dier.Soort))
            .Where(d => d.Id != dier.Id)
            .ToList();

        DierFiche fiche = new DierFiche
        {
            Dier = dier,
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

        return Ok(await _dierRepository.GetSoortenAsync());
    }

    [HttpGet("sorteren/leeftijd")]
    public async Task<ActionResult<List<Dier>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET /dieren/sorteren/leeftijd, descending: {Descending}", descending);

        return Ok(await _dierRepository.GetSortedByLeeftijdAsync(descending));
    }

    [HttpGet("tellen/soort/{soort}")]
    public async Task<ActionResult> CountPerSoort(string soort)
    {
        _logger.LogInformation("GET /dieren/tellen/soort/{Soort}", soort);

        int count = await _dierRepository.CountBySoortAsync(soort);

        return Ok(new { count });
    }

    [HttpGet("exists/soort/{soort}")]
    public async Task<ActionResult> ExistsSoort(string soort)
    {
        _logger.LogInformation("GET /dieren/exists/soort/{Soort}", soort);

        bool exists = await _dierRepository.HasAnyWithSoortAsync(soort);

        return Ok(new { exists });
    }

    [HttpGet("leeftijd/gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET /dieren/leeftijd/gemiddelde");

        double gemiddelde = await _dierRepository.GetGemiddeldeLeeftijdAsync();

        return Ok(new { gemiddelde });
    }

    [HttpGet("leeftijd/gemiddelde/soort/{soort}")]
    public async Task<ActionResult> GetGemiddeldePerSoort(string soort)
    {
        _logger.LogInformation("GET /dieren/leeftijd/gemiddelde/soort/{Soort}", soort);

        double gemiddelde = await _dierRepository.GetGemiddeldeLeeftijdBySoortAsync(soort);

        return Ok(new { gemiddelde });
    }

    [HttpGet("leeftijd/grenzen")]
    public async Task<ActionResult> GetGrenzen()
    {
        _logger.LogInformation("GET /dieren/leeftijd/grenzen");

        return Ok(new
        {
            jongste = await _dierRepository.GetJongsteLeeftijdAsync(),
            oudste = await _dierRepository.GetOudsteLeeftijdAsync()
        });
    }
}
