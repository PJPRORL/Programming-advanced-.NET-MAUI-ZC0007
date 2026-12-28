using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("herstellingen")]
public class HerstellingController : ControllerBase
{
    private readonly HerstelplaatsContext _context;
    private readonly ILogger<HerstellingController> _logger;

    public HerstellingController(HerstelplaatsContext context, ILogger<HerstellingController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Herstelling>> GetHerstellingen()
    {
        _logger.LogInformation("GET /herstellingen");

        return Ok(_context.Herstellingen.OrderBy(h => h.Id).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Herstelling> GetHerstelling(int id)
    {
        _logger.LogInformation("GET /herstellingen/{Id}", id);

        Herstelling? herstelling = _context.Herstellingen.Find(id);

        if (herstelling == null)
        {
            _logger.LogWarning("Geen herstelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(herstelling);
    }

    [HttpGet("status/{status}")]
    public ActionResult<List<Herstelling>> GetByStatus(string status)
    {
        _logger.LogInformation("GET /herstellingen/status/{Status}", status);

        List<Herstelling> herstellingen = _context.Herstellingen
            .Where(h => h.Status.ToLower() == status.ToLower())
            .OrderBy(h => h.Id)
            .ToList();

        return Ok(herstellingen);
    }

    [HttpPost]
    public ActionResult<Herstelling> PostHerstelling(Herstelling herstelling)
    {
        herstelling.Id = (_context.Herstellingen.Max(h => (int?)h.Id) ?? 0) + 1;

        _context.Herstellingen.Add(herstelling);
        _context.SaveChanges();

        _logger.LogInformation("Herstelling aangemaakt met Id {Id}", herstelling.Id);

        return CreatedAtAction(nameof(GetHerstelling), new { id = herstelling.Id }, herstelling);
    }

    [HttpPut("{id}")]
    public ActionResult PutHerstelling(int id, Herstelling herstelling)
    {
        _logger.LogInformation("PUT /herstellingen/{Id}", id);

        Herstelling? bestaand = _context.Herstellingen.Find(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen herstelling met Id {Id}", id);
            return NotFound();
        }

        bestaand.KlantNaam = herstelling.KlantNaam;
        bestaand.Toestel = herstelling.Toestel;
        bestaand.Probleem = herstelling.Probleem;
        bestaand.Status = herstelling.Status;
        bestaand.Kostprijs = herstelling.Kostprijs;

        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteHerstelling(int id)
    {
        _logger.LogInformation("DELETE /herstellingen/{Id}", id);

        Herstelling? herstelling = _context.Herstellingen.Find(id);

        if (herstelling == null)
        {
            _logger.LogError("Geen herstelling om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        _context.Herstellingen.Remove(herstelling);
        _context.SaveChanges();

        return NoContent();
    }
}
