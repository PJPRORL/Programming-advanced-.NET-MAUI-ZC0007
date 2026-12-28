using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestellijnController : ControllerBase
{
    private readonly BestellijnContext _context;
    private readonly ILogger<BestellijnController> _logger;

    public BestellijnController(
        BestellijnContext context,
        ILogger<BestellijnController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Bestellijn>> GetActief()
    {
        _logger.LogInformation("GET api/bestellijn");

        return Ok(_context.Bestellijnen.Where(b => b.IsActief).OrderBy(b => b.Id).ToList());
    }

    [HttpGet("alles")]
    public ActionResult<List<Bestellijn>> GetAlles()
    {
        _logger.LogInformation("GET api/bestellijn/alles");

        return Ok(_context.Bestellijnen.OrderBy(b => b.Id).ToList());
    }

    [HttpGet("{id}")]
    public ActionResult<Bestellijn> GetById(int id)
    {
        _logger.LogInformation("GET api/bestellijn/{Id}", id);

        Bestellijn? lijn = _context.Bestellijnen.Find(id);

        // geschrapt telt hier als "bestaat niet"
        if (lijn == null || !lijn.IsActief)
        {
            return NietGevonden($"We vonden geen actieve bestellijn met Id {id}.");
        }

        return Ok(lijn);
    }

    [HttpPost]
    public ActionResult<Bestellijn> VoegToe(Bestellijn lijn)
    {
        _logger.LogInformation("POST api/bestellijn");

        string? fout = Controleer(lijn);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        lijn.IsActief = true;
        lijn.Id = 0;
        _context.Bestellijnen.Add(lijn);
        _context.SaveChanges();

        return CreatedAtAction(nameof(GetById), new { id = lijn.Id }, lijn);
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Bestellijn lijn)
    {
        _logger.LogInformation("PUT api/bestellijn/{Id}", id);

        Bestellijn? bestaand = _context.Bestellijnen.Find(id);

        if (bestaand == null || !bestaand.IsActief)
        {
            return NietGevonden($"We vonden geen actieve bestellijn met Id {id}.");
        }

        string? fout = Controleer(lijn);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        bestaand.Omschrijving = lijn.Omschrijving;
        bestaand.Aantal = lijn.Aantal;
        bestaand.StukPrijs = lijn.StukPrijs;
        _context.SaveChanges();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Schrap(int id)
    {
        _logger.LogInformation("DELETE api/bestellijn/{Id}", id);

        Bestellijn? lijn = _context.Bestellijnen.Find(id);

        if (lijn == null || !lijn.IsActief)
        {
            _logger.LogError("Geen actieve bestellijn om te schrappen met Id {Id}", id);
            return NotFound($"Kan bestellijn met Id {id} niet schrappen, omdat deze niet gevonden is.");
        }

        lijn.IsActief = false;
        _context.SaveChanges();

        return NoContent();
    }

    [HttpPut("herstel/{id}")]
    public ActionResult Herstel(int id)
    {
        _logger.LogInformation("PUT api/bestellijn/herstel/{Id}", id);

        Bestellijn? lijn = _context.Bestellijnen.Find(id);

        if (lijn == null)
        {
            return NietGevonden($"We vonden geen bestellijn met Id {id}.");
        }

        if (lijn.IsActief)
        {
            return Geweigerd("Deze bestellijn is niet geschrapt.");
        }

        lijn.IsActief = true;
        _context.SaveChanges();

        return NoContent();
    }

    [HttpGet("totaal")]
    public ActionResult<double> GetTotaal()
    {
        _logger.LogInformation("GET api/bestellijn/totaal");

        return Ok(Totaal(true));
    }

    [HttpGet("fiche")]
    public ActionResult<BestelFiche> GetFiche()
    {
        _logger.LogInformation("GET api/bestellijn/fiche");

        return Ok(MaakFiche());
    }

    [HttpDelete]
    public ActionResult<BestelFiche> SchrapAlles()
    {
        _logger.LogInformation("DELETE api/bestellijn");

        List<Bestellijn> actief = _context.Bestellijnen.Where(b => b.IsActief).ToList();

        if (actief.Count == 0)
        {
            return Geweigerd("Er zijn geen actieve bestellijnen om te schrappen.");
        }

        foreach (Bestellijn lijn in actief)
        {
            lijn.IsActief = false;
        }

        _context.SaveChanges();

        return Ok(MaakFiche());
    }

    private BestelFiche MaakFiche()
    {
        int actief = _context.Bestellijnen.Count(b => b.IsActief);

        return new BestelFiche
        {
            AantalActieveLijnen = actief,
            AantalGeschrapteLijnen = _context.Bestellijnen.Count(b => !b.IsActief),
            TotaalActief = Totaal(true),
            TotaalGeschrapt = Totaal(false),
            DuursteActieveLijn = _context.Bestellijnen
                .Where(b => b.IsActief)
                .OrderByDescending(b => b.Aantal * b.StukPrijs)
                .FirstOrDefault(),
            IsLeeg = actief == 0
        };
    }

    // de database telt op, wij ronden af: een double heeft soms een staartje
    private double Totaal(bool actief)
    {
        double som = _context.Bestellijnen
            .Where(b => b.IsActief == actief)
            .Sum(b => b.Aantal * b.StukPrijs);

        return Math.Round(som, 2);
    }

    private string? Controleer(Bestellijn lijn)
    {
        if (string.IsNullOrWhiteSpace(lijn.Omschrijving))
        {
            return "Een bestellijn moet een omschrijving hebben.";
        }

        if (lijn.Omschrijving.Length > 200)
        {
            return "De omschrijving mag hoogstens 200 tekens lang zijn.";
        }

        if (lijn.Aantal < 1)
        {
            return "Het aantal moet minstens 1 zijn.";
        }

        if (lijn.StukPrijs <= 0)
        {
            return "De stukprijs moet groter zijn dan 0.";
        }

        return null;
    }

    // loggen en antwoorden op één plaats
    private NotFoundObjectResult NietGevonden(string reden)
    {
        _logger.LogWarning("404: {Reden}", reden);
        return NotFound(reden);
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }
}
