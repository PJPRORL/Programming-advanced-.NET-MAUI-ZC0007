using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtikelController : ControllerBase
{
    private readonly IArtikelRepository _artikelRepository;
    private readonly ILogger<ArtikelController> _logger;

    public ArtikelController(
        IArtikelRepository artikelRepository,
        ILogger<ArtikelController> logger)
    {
        _artikelRepository = artikelRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Artikel>>> GetAlle()
    {
        _logger.LogInformation("GET api/artikel");

        return Ok(await _artikelRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Artikel>> GetById(int id)
    {
        _logger.LogInformation("GET api/artikel/{Id}", id);

        Artikel? artikel = await _artikelRepository.GetByIdAsync(id);

        if (artikel == null)
        {
            _logger.LogWarning("Geen artikel met Id {Id}", id);
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        return Ok(artikel);
    }

    [HttpGet("soort/{soort}")]
    public async Task<ActionResult<List<Artikel>>> GetPerSoort(string soort)
    {
        _logger.LogInformation("GET api/artikel/soort/{Soort}", soort);

        List<Artikel> artikelen = await _artikelRepository.GetBySoortAsync(soort);

        if (artikelen.Count == 0)
        {
            _logger.LogWarning("Geen artikelen van de soort {Soort}", soort);
            return NotFound($"We vonden geen artikelen van de soort {soort}.");
        }

        return Ok(artikelen);
    }

    [HttpGet("voorradig")]
    public async Task<ActionResult<List<Artikel>>> GetVoorradig()
    {
        _logger.LogInformation("GET api/artikel/voorradig");

        return Ok(await _artikelRepository.GetVoorradigAsync());
    }

    [HttpGet("merk/{merk}")]
    public async Task<ActionResult<List<Artikel>>> GetPerMerk(string merk)
    {
        _logger.LogInformation("GET api/artikel/merk/{Merk}", merk);

        List<Artikel> artikelen = await _artikelRepository.GetByMerkAsync(merk);

        if (artikelen.Count == 0)
        {
            _logger.LogWarning("Geen artikelen van het merk {Merk}", merk);
            return NotFound($"We vonden geen artikelen van het merk {merk}.");
        }

        return Ok(artikelen);
    }

    [HttpGet("fiche/{id}")]
    public async Task<ActionResult<ArtikelFiche>> GetFiche(int id)
    {
        _logger.LogInformation("GET api/artikel/fiche/{Id}", id);

        Artikel? artikel = await _artikelRepository.GetByIdAsync(id);

        if (artikel == null)
        {
            _logger.LogWarning("Geen artikel met Id {Id}", id);
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        // de repository geeft de gegevens, de controller stelt de fiche samen
        List<Artikel> andere = (await _artikelRepository.GetBySoortAsync(artikel.Soort))
            .Where(a => a.Id != artikel.Id)
            .ToList();

        ArtikelFiche fiche = new ArtikelFiche
        {
            Artikel = artikel,
            IsVoorradig = artikel.AantalOpVoorraad > 0,
            AantalVanDezelfdeSoort = andere.Count,
            IsGoedkoopsteVanDeSoort = !andere.Any(a => a.Prijs < artikel.Prijs)
        };

        return Ok(fiche);
    }

    [HttpGet("merken")]
    public async Task<ActionResult<List<string>>> GetMerken()
    {
        _logger.LogInformation("GET api/artikel/merken");

        return Ok(await _artikelRepository.GetMerkenAsync());
    }

    [HttpGet("sorteren/prijs")]
    public async Task<ActionResult<List<Artikel>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET api/artikel/sorteren/prijs, descending: {Descending}", descending);

        return Ok(await _artikelRepository.GetSortedByPrijsAsync(descending));
    }

    [HttpGet("tellen/soort/{soort}")]
    public async Task<ActionResult> CountPerSoort(string soort)
    {
        _logger.LogInformation("GET api/artikel/tellen/soort/{Soort}", soort);

        int count = await _artikelRepository.CountBySoortAsync(soort);

        return Ok(new { count });
    }

    [HttpGet("exists/merk/{merk}")]
    public async Task<ActionResult> ExistsMerk(string merk)
    {
        _logger.LogInformation("GET api/artikel/exists/merk/{Merk}", merk);

        bool exists = await _artikelRepository.HasAnyVanMerkAsync(merk);

        return Ok(new { exists });
    }
}
