using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VentilatorController : ControllerBase
{
    private readonly VentilatorContext _context;
    private readonly ILogger<VentilatorController> _logger;

    public VentilatorController(
        VentilatorContext context,
        ILogger<VentilatorController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Ventilator>> GetAlle()
    {
        _logger.LogInformation("GET api/ventilator");

        return Ok(_context.Ventilatoren.OrderBy(x => x.Id).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Ventilator> GetById(int id)
    {
        _logger.LogInformation("GET api/ventilator/{Id}", id);

        Ventilator? ventilator = _context.Ventilatoren.Find(id);

        if (ventilator == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"We vonden geen ventilator met Id {id}.");
        }

        return Ok(ventilator);
    }

    [HttpPost]
    public ActionResult<Ventilator> VoegToe(Ventilator ventilator)
    {
        _logger.LogInformation("POST api/ventilator");

        string? fout = Controleer(ventilator);
        if (fout != null)
        {
            _logger.LogWarning("Ventilator geweigerd: {Reden}", fout);
            return BadRequest(fout);
        }

        // Id 0: de database kiest het Id. Na SaveChanges staat het erin
        ventilator.Id = 0;
        _context.Ventilatoren.Add(ventilator);
        _context.SaveChanges();
        Bewaar("toegevoegd", ventilator.Id);

        return CreatedAtAction(nameof(GetById), new { id = ventilator.Id }, ventilator);
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Ventilator ventilator)
    {
        _logger.LogInformation("PUT api/ventilator/{Id}", id);

        Ventilator? bestaand = _context.Ventilatoren.Find(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"Kan geen ventilator bijwerken met Id {id}, omdat deze niet bestaat.");
        }

        string? fout = Controleer(ventilator);
        if (fout != null)
        {
            _logger.LogWarning("Wijziging geweigerd: {Reden}", fout);
            return BadRequest(fout);
        }

        bestaand.Merk = ventilator.Merk;
        bestaand.AfmetingInMm = ventilator.AfmetingInMm;
        bestaand.Verlichting = ventilator.Verlichting;
        bestaand.Prijs = ventilator.Prijs;
        _context.SaveChanges();
        Bewaar("bijgewerkt", id);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/ventilator/{Id}", id);

        Ventilator? bestaand = _context.Ventilatoren.Find(id);

        if (bestaand == null)
        {
            _logger.LogError("Geen ventilator met Id {Id}", id);
            return NotFound($"Kan ventilator met Id {id} niet verwijderen, omdat deze niet gevonden is.");
        }

        _context.Ventilatoren.Remove(bestaand);
        _context.SaveChanges();
        Bewaar("verwijderd", id);

        return NoContent();
    }

    [HttpPut("vervang/{id}")]
    public ActionResult<Ventilator> Vervang(int id, Ventilator ventilator)
    {
        _logger.LogInformation("PUT api/ventilator/vervang/{Id}", id);

        // 1. eerst alles controleren
        Ventilator? oud = _context.Ventilatoren.Find(id);

        if (oud == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"Kan ventilator met Id {id} niet vervangen, omdat deze niet gevonden is.");
        }

        string? fout = Controleer(ventilator);
        if (fout != null)
        {
            _logger.LogWarning("Vervanging geweigerd: {Reden}", fout);
            return BadRequest(fout);
        }

        // 2. pas daarna iets veranderen
        ventilator.Id = 0;
        _context.Ventilatoren.Remove(oud);
        _context.Ventilatoren.Add(ventilator);
        _context.SaveChanges();
        Bewaar("verwijderd", id);
        Bewaar("toegevoegd", ventilator.Id);

        return CreatedAtAction(nameof(GetById), new { id = ventilator.Id }, ventilator);
    }

    [HttpGet("historiek")]
    public ActionResult<List<Wijziging>> GetHistoriek()
    {
        _logger.LogInformation("GET api/ventilator/historiek");

        return Ok(_context.Wijzigingen.OrderBy(x => x.Id).ToList());
    }

    private void Bewaar(string actie, int ventilatorId)
    {
        _context.Wijzigingen.Add(new Wijziging { Actie = actie, VentilatorId = ventilatorId });
        _context.SaveChanges();
    }

    // Geeft de foutboodschap terug, of null als alles in orde is.
    private string? Controleer(Ventilator ventilator)
    {
        if (string.IsNullOrWhiteSpace(ventilator.Merk))
        {
            return "Een ventilator moet een merk hebben.";
        }

        if (ventilator.Merk.Length > 50)
        {
            return "Het merk mag hoogstens 50 tekens lang zijn.";
        }

        if (ventilator.Verlichting.Length > 20)
        {
            return "De verlichting mag hoogstens 20 tekens lang zijn.";
        }

        if (ventilator.AfmetingInMm != 120 && ventilator.AfmetingInMm != 140)
        {
            return "We verkopen enkel ventilatoren van 120 of 140 mm.";
        }

        if (ventilator.Prijs <= 0)
        {
            return "De prijs moet groter zijn dan 0.";
        }

        return null;
    }
}
