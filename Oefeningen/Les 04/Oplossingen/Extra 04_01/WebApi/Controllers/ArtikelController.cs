using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtikelController : ControllerBase
{
    private readonly ArtikelContext _context;
    private readonly ILogger<ArtikelController> _logger;

    public ArtikelController(
        ArtikelContext context,
        ILogger<ArtikelController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Artikel>> GetAlle()
    {
        _logger.LogInformation("GET api/artikel");

        return Ok(_context.Artikelen.OrderBy(x => x.Id).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Artikel> GetById(int id)
    {
        _logger.LogInformation("GET api/artikel/{Id}", id);

        Artikel? artikel = _context.Artikelen.Find(id);

        if (artikel == null)
        {
            _logger.LogWarning("Geen artikel met Id {Id}", id);
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        return Ok(artikel);
    }

    [HttpGet("soort/{soort}")]
    public ActionResult<List<Artikel>> GetPerSoort(string soort)
    {
        _logger.LogInformation("GET api/artikel/soort/{Soort}", soort);

        List<Artikel> artikelen = _context.Artikelen
        .Where(a => a.Soort.ToLower() == soort.ToLower())
        .OrderBy(a => a.Id)
        .ToList();

        if (artikelen.Count == 0)
        {
            _logger.LogWarning("Geen artikelen van de soort {Soort}", soort);
            return NotFound($"We vonden geen artikelen van de soort {soort}.");
        }

        return Ok(artikelen);
    }

    [HttpGet("voorradig")]
    public ActionResult<List<Artikel>> GetVoorradig()
    {
        _logger.LogInformation("GET api/artikel/voorradig");

        return Ok(_context.Artikelen.Where(a => a.AantalOpVoorraad > 0).OrderBy(a => a.Id).ToList());
    }

    [HttpGet("merk/{merk}")]
    public ActionResult<List<Artikel>> GetPerMerk(string merk)
    {
        _logger.LogInformation("GET api/artikel/merk/{Merk}", merk);

        List<Artikel> artikelen = _context.Artikelen
        .Where(a => a.Merk.ToLower() == merk.ToLower())
        .OrderBy(a => a.Id)
        .ToList();

        if (artikelen.Count == 0)
        {
            _logger.LogWarning("Geen artikelen van het merk {Merk}", merk);
            return NotFound($"We vonden geen artikelen van het merk {merk}.");
        }

        return Ok(artikelen);
    }

    [HttpGet("fiche/{id}")]
    public ActionResult<ArtikelFiche> GetFiche(int id)
    {
        _logger.LogInformation("GET api/artikel/fiche/{Id}", id);

        Artikel? artikel = _context.Artikelen.Find(id);

        if (artikel == null)
        {
            _logger.LogWarning("Geen artikel met Id {Id}", id);
            return NotFound($"We vonden geen artikel met Id {id}.");
        }

        List<Artikel> andere = _context.Artikelen
            .Where(a => a.Soort == artikel.Soort && a.Id != artikel.Id)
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
}
