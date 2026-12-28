using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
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
    public ActionResult<List<Dier>> GetAlle()
    {
        _logger.LogInformation("GET api/dier");

        return Ok(_dierRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Dier> GetById(int id)
    {
        _logger.LogInformation("GET api/dier/{Id}", id);

        Dier? dier = _dierRepository.GetById(id);

        if (dier == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound($"We vonden geen dier met Id {id}.");
        }

        return Ok(dier);
    }

    [HttpGet("soort/{soort}")]
    public ActionResult<List<Dier>> GetPerSoort(string soort)
    {
        _logger.LogInformation("GET api/dier/soort/{Soort}", soort);

        List<Dier> dieren = _dierRepository.GetBySoort(soort);

        if (dieren.Count == 0)
        {
            _logger.LogWarning("Geen dieren van de soort {Soort}", soort);
            return NotFound($"We hebben op dit moment geen {soort} in het asiel.");
        }

        return Ok(dieren);
    }

    [HttpGet("jong")]
    public ActionResult<List<Dier>> GetJong()
    {
        _logger.LogInformation("GET api/dier/jong");

        return Ok(_dierRepository.GetJong());
    }

    [HttpGet("zoek/{tekst}")]
    public ActionResult<List<Dier>> Zoek(string tekst)
    {
        _logger.LogInformation("GET api/dier/zoek/{Tekst}", tekst);

        List<Dier> dieren = _dierRepository.ZoekOpNaam(tekst);

        if (dieren.Count == 0)
        {
            _logger.LogWarning("Geen dier met {Tekst} in de naam", tekst);
            return NotFound($"We vonden geen dier waarvan de naam {tekst} bevat.");
        }

        return Ok(dieren);
    }

    [HttpGet("fiche/{id}")]
    public ActionResult<DierFiche> GetFiche(int id)
    {
        _logger.LogInformation("GET api/dier/fiche/{Id}", id);

        Dier? dier = _dierRepository.GetById(id);

        if (dier == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound($"We vonden geen dier met Id {id}.");
        }

        List<Dier> andere = _dierRepository.GetBySoort(dier.Soort)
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
}
