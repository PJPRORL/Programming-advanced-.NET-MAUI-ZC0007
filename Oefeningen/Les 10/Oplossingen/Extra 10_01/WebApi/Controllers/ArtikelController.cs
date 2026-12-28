using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Artikelen;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtikelController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<ArtikelController> _logger;

    public ArtikelController(IUnitOfWork uow, ILogger<ArtikelController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<ArtikelDto>>> GetAlle()
    {
        _logger.LogInformation("GET api/artikel");

        return Ok((await _uow.ArtikelRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<ArtikelDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ArtikelDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/artikel/{Id}", id);

        Artikel? artikel = await _uow.ArtikelRepository.GetByIdAsync(id);

        if (artikel == null)
        {
            _logger.LogWarning("Geen artikel met Id {Id}", id);
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        return Ok(artikel.Adapt<ArtikelDto>());
    }

    [HttpGet("soort/{soort}")]
    public async Task<ActionResult<List<ArtikelDto>>> GetPerSoort(string soort)
    {
        _logger.LogInformation("GET api/artikel/soort/{Soort}", soort);

        List<Artikel> artikelen = await _uow.ArtikelRepository.GetBySoortAsync(soort);

        if (artikelen.Count == 0)
        {
            _logger.LogWarning("Geen artikelen van de soort {Soort}", soort);
            return NotFound($"We vonden geen artikelen van de soort {soort}.");
        }

        return Ok(artikelen.Adapt<List<ArtikelDto>>());
    }

    [HttpGet("voorradig")]
    public async Task<ActionResult<List<ArtikelDto>>> GetVoorradig()
    {
        _logger.LogInformation("GET api/artikel/voorradig");

        return Ok((await _uow.ArtikelRepository.GetVoorradigAsync()).Adapt<List<ArtikelDto>>());
    }

    [HttpGet("merk/{merk}")]
    public async Task<ActionResult<List<ArtikelDto>>> GetPerMerk(string merk)
    {
        _logger.LogInformation("GET api/artikel/merk/{Merk}", merk);

        List<Artikel> artikelen = await _uow.ArtikelRepository.GetByMerkAsync(merk);

        if (artikelen.Count == 0)
        {
            _logger.LogWarning("Geen artikelen van het merk {Merk}", merk);
            return NotFound($"We vonden geen artikelen van het merk {merk}.");
        }

        return Ok(artikelen.Adapt<List<ArtikelDto>>());
    }

    [HttpGet("fiche/{id}")]
    public async Task<ActionResult<ArtikelFiche>> GetFiche(int id)
    {
        _logger.LogInformation("GET api/artikel/fiche/{Id}", id);

        Artikel? artikel = await _uow.ArtikelRepository.GetByIdAsync(id);

        if (artikel == null)
        {
            _logger.LogWarning("Geen artikel met Id {Id}", id);
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        // de repository geeft de gegevens, de controller stelt de fiche samen
        List<Artikel> andere = (await _uow.ArtikelRepository.GetBySoortAsync(artikel.Soort))
            .Where(a => a.Id != artikel.Id)
            .ToList();

        ArtikelFiche fiche = new ArtikelFiche
        {
            Artikel = artikel.Adapt<ArtikelDto>(),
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

        return Ok(await _uow.ArtikelRepository.GetMerkenAsync());
    }

    [HttpGet("sorteren/prijs")]
    public async Task<ActionResult<List<ArtikelDto>>> GetGesorteerd([FromQuery] bool descending = false)
    {
        _logger.LogInformation("GET api/artikel/sorteren/prijs, descending: {Descending}", descending);

        return Ok((await _uow.ArtikelRepository.GetSortedByPrijsAsync(descending)).Adapt<List<ArtikelDto>>());
    }

    [HttpGet("tellen/soort/{soort}")]
    public async Task<ActionResult> CountPerSoort(string soort)
    {
        _logger.LogInformation("GET api/artikel/tellen/soort/{Soort}", soort);

        int count = await _uow.ArtikelRepository.CountBySoortAsync(soort);

        return Ok(new { count });
    }

    [HttpGet("exists/merk/{merk}")]
    public async Task<ActionResult> ExistsMerk(string merk)
    {
        _logger.LogInformation("GET api/artikel/exists/merk/{Merk}", merk);

        bool exists = await _uow.ArtikelRepository.HasAnyVanMerkAsync(merk);

        return Ok(new { exists });
    }

    [HttpPut("{id}/leverancier/{leverancierId}")]
    public async Task<ActionResult> WijzigLeverancier(int id, int leverancierId)
    {
        _logger.LogInformation("PUT api/artikel/{Id}/leverancier/{LeverancierId}", id, leverancierId);

        Artikel? artikel = await _uow.ArtikelRepository.GetByIdAsync(id);

        if (artikel == null)
        {
            _logger.LogWarning("Geen artikel met Id {Id}", id);
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        if (!await _uow.LeverancierRepository.ExistsAsync(leverancierId))
        {
            _logger.LogWarning("Geen leverancier met Id {Id}", leverancierId);
            return BadRequest($"We vonden geen leverancier met Id {leverancierId}.");
        }

        if (artikel.LeverancierId == leverancierId)
        {
            _logger.LogWarning("Artikel {Id} komt al van leverancier {LeverancierId}", id, leverancierId);
            return BadRequest("Dit artikel komt al van deze leverancier.");
        }

        // het artikel wordt al gevolgd: één waarde aanpassen volstaat
        artikel.LeverancierId = leverancierId;
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<ArtikelDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET api/artikel/{Id}/details", id);

        Artikel? artikel = await _uow.ArtikelRepository.GetArtikelMetLeverancierAsync(id);

        if (artikel == null)
        {
            _logger.LogWarning("Geen artikel met Id {Id}", id);
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        return Ok(artikel.Adapt<ArtikelDetailsDto>());
    }

    [HttpPost]
    public async Task<ActionResult<ArtikelDto>> VoegToe(ArtikelWriteDto dto)
    {
        _logger.LogInformation("POST api/artikel");

        await ControleerLeverancierAsync(dto);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Artikel artikel = dto.Adapt<Artikel>();

        _uow.ArtikelRepository.Add(artikel);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = artikel.Id }, artikel.Adapt<ArtikelDto>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, ArtikelWriteDto dto)
    {
        _logger.LogInformation("PUT api/artikel/{Id}", id);

        Artikel? bestaand = await _uow.ArtikelRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen artikel met Id {Id}", id);
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        await ControleerLeverancierAsync(dto);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        dto.Adapt(bestaand);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    private async Task ControleerLeverancierAsync(ArtikelWriteDto dto)
    {
        if (!await _uow.LeverancierRepository.ExistsAsync(dto.LeverancierId))
        {
            ModelState.AddModelError(nameof(dto.LeverancierId), $"We vonden geen leverancier met Id {dto.LeverancierId}.");
        }
    }
}
