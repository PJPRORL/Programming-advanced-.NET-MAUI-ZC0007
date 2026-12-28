using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("evenementen")]
public class EvenementController : ControllerBase
{
    private readonly EvenementContext _context;
    private readonly ILogger<EvenementController> _logger;

    public EvenementController(EvenementContext context, ILogger<EvenementController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Evenement>> GetEvenementen()
    {
        _logger.LogInformation("GET /evenementen");

        return Ok(_context.Evenementen.OrderBy(e => e.Id).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Evenement> GetEvenement(int id)
    {
        _logger.LogInformation("GET /evenementen/{Id}", id);

        Evenement? evenement = _context.Evenementen.Find(id);

        if (evenement == null)
        {
            _logger.LogWarning("Geen evenement met Id {Id}", id);
            return NotFound();
        }

        return Ok(evenement);
    }

    [HttpGet("locatie/{locatie}")]
    public ActionResult<List<Evenement>> GetEvenementenByLocatie(string locatie)
    {
        _logger.LogInformation("GET /evenementen/locatie/{Locatie}", locatie);

        List<Evenement> evenementen = _context.Evenementen
            .Where(e => e.Locatie.ToLower() == locatie.ToLower())
            .OrderBy(e => e.Id)
            .ToList();

        return Ok(evenementen);
    }

    [HttpPost]
    public ActionResult<Evenement> PostEvenement(Evenement evenement)
    {
        // (int?) geeft null bij een lege tabel, en ?? 0 maakt er 0 van
        int hoogste = _context.Evenementen.Max(e => (int?)e.Id) ?? 0;
        evenement.Id = hoogste + 1;

        _context.Evenementen.Add(evenement);
        _context.SaveChanges();

        _logger.LogInformation("Evenement aangemaakt met Id {Id}", evenement.Id);

        return CreatedAtAction(nameof(GetEvenement), new { id = evenement.Id }, evenement);
    }

    [HttpPut("{id}")]
    public ActionResult PutEvenement(int id, Evenement evenement)
    {
        _logger.LogInformation("PUT /evenementen/{Id}", id);

        Evenement? bestaand = _context.Evenementen.Find(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen evenement met Id {Id}", id);
            return NotFound();
        }

        bestaand.Naam = evenement.Naam;
        bestaand.Locatie = evenement.Locatie;
        bestaand.Datum = evenement.Datum;
        bestaand.MaxDeelnemers = evenement.MaxDeelnemers;
        bestaand.GeregistreerdeDeelnemers = evenement.GeregistreerdeDeelnemers;

        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteEvenement(int id)
    {
        _logger.LogInformation("DELETE /evenementen/{Id}", id);

        Evenement? evenement = _context.Evenementen.Find(id);

        if (evenement == null)
        {
            _logger.LogError("Geen evenement om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        _context.Evenementen.Remove(evenement);
        _context.SaveChanges();

        return NoContent();
    }
}
