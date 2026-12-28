using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("dieren")]
public class DierController : ControllerBase
{
    private readonly AsielContext _context;
    private readonly ILogger<DierController> _logger;

    public DierController(AsielContext context, ILogger<DierController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Dier>> GetAlle()
    {
        _logger.LogInformation("GET /dieren");

        return Ok(_context.Dieren.OrderBy(d => d.Id).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Dier> GetById(int id)
    {
        _logger.LogInformation("GET /dieren/{Id}", id);

        Dier? dier = _context.Dieren.Find(id);

        if (dier == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound();
        }

        return Ok(dier);
    }

    [HttpGet("soort/{soort}")]
    public ActionResult<List<Dier>> GetPerSoort(string soort)
    {
        _logger.LogInformation("GET /dieren/soort/{Soort}", soort);

        List<Dier> dieren = _context.Dieren
            .Where(d => d.Soort.ToLower() == soort.ToLower())
            .OrderBy(d => d.Id)
            .ToList();

        return Ok(dieren);
    }

    [HttpGet("jong")]
    public ActionResult<List<Dier>> GetJong()
    {
        _logger.LogInformation("GET /dieren/jong");

        List<Dier> dieren = _context.Dieren
            .Where(d => d.LeeftijdInJaren < 2)
            .OrderBy(d => d.Id)
            .ToList();

        return Ok(dieren);
    }

    [HttpGet("zoek/{tekst}")]
    public ActionResult<List<Dier>> Zoek(string tekst)
    {
        _logger.LogInformation("GET /dieren/zoek/{Tekst}", tekst);

        List<Dier> dieren = _context.Dieren
            .Where(d => d.Naam.ToLower().Contains(tekst.ToLower()))
            .OrderBy(d => d.Id)
            .ToList();

        return Ok(dieren);
    }

    [HttpGet("fiche/{id}")]
    public ActionResult<DierFiche> GetFiche(int id)
    {
        _logger.LogInformation("GET /dieren/fiche/{Id}", id);

        Dier? dier = _context.Dieren.Find(id);

        if (dier == null)
        {
            _logger.LogWarning("Geen dier met Id {Id}", id);
            return NotFound();
        }

        List<Dier> andere = _context.Dieren
            .Where(d => d.Soort == dier.Soort && d.Id != dier.Id)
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
