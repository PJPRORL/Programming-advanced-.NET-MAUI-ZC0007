using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestellijnController : ControllerBase
{
    private readonly IBestellijnRepository _bestellijnRepository;
    private readonly ILogger<BestellijnController> _logger;

    public BestellijnController(
        IBestellijnRepository bestellijnRepository,
        ILogger<BestellijnController> logger)
    {
        _bestellijnRepository = bestellijnRepository;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Bestellijn>> GetActief()
    {
        _logger.LogInformation("GET api/bestellijn");

        return Ok(_bestellijnRepository.GetActief());
    }

    [HttpGet("alles")]
    public ActionResult<List<Bestellijn>> GetAlles()
    {
        _logger.LogInformation("GET api/bestellijn/alles");

        return Ok(_bestellijnRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Bestellijn> GetById(int id)
    {
        _logger.LogInformation("GET api/bestellijn/{Id}", id);

        Bestellijn? lijn = _bestellijnRepository.GetById(id);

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
        Bestellijn nieuw = _bestellijnRepository.Create(lijn);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Bestellijn lijn)
    {
        _logger.LogInformation("PUT api/bestellijn/{Id}", id);

        Bestellijn? bestaand = _bestellijnRepository.GetById(id);

        if (bestaand == null || !bestaand.IsActief)
        {
            return NietGevonden($"We vonden geen actieve bestellijn met Id {id}.");
        }

        string? fout = Controleer(lijn);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        lijn.IsActief = true;
        _bestellijnRepository.Update(id, lijn);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Schrap(int id)
    {
        _logger.LogInformation("DELETE api/bestellijn/{Id}", id);

        Bestellijn? lijn = _bestellijnRepository.GetById(id);

        if (lijn == null || !lijn.IsActief)
        {
            return NietGevonden($"Kan bestellijn met Id {id} niet schrappen, omdat deze niet gevonden is.");
        }

        lijn.IsActief = false;
        _bestellijnRepository.Update(id, lijn);

        return NoContent();
    }

    [HttpPut("herstel/{id}")]
    public ActionResult Herstel(int id)
    {
        _logger.LogInformation("PUT api/bestellijn/herstel/{Id}", id);

        Bestellijn? lijn = _bestellijnRepository.GetById(id);

        if (lijn == null)
        {
            return NietGevonden($"We vonden geen bestellijn met Id {id}.");
        }

        if (lijn.IsActief)
        {
            return Geweigerd("Deze bestellijn is niet geschrapt.");
        }

        lijn.IsActief = true;
        _bestellijnRepository.Update(id, lijn);

        return NoContent();
    }

    [HttpGet("totaal")]
    public ActionResult<decimal> GetTotaal()
    {
        _logger.LogInformation("GET api/bestellijn/totaal");

        return Ok(_bestellijnRepository.GetActief().Sum(l => l.Aantal * l.StukPrijs));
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

        List<Bestellijn> actief = _bestellijnRepository.GetActief();

        if (actief.Count == 0)
        {
            return Geweigerd("Er zijn geen actieve bestellijnen om te schrappen.");
        }

        foreach (Bestellijn lijn in actief)
        {
            lijn.IsActief = false;
            _bestellijnRepository.Update(lijn.Id, lijn);
        }

        return Ok(MaakFiche());
    }

    private BestelFiche MaakFiche()
    {
        List<Bestellijn> actief = _bestellijnRepository.GetActief();
        List<Bestellijn> geschrapt = _bestellijnRepository.GetAll().Where(l => !l.IsActief).ToList();

        return new BestelFiche
        {
            AantalActieveLijnen = actief.Count,
            AantalGeschrapteLijnen = geschrapt.Count,
            TotaalActief = actief.Sum(l => l.Aantal * l.StukPrijs),
            TotaalGeschrapt = geschrapt.Sum(l => l.Aantal * l.StukPrijs),
            DuursteActieveLijn = actief.OrderByDescending(l => l.Aantal * l.StukPrijs).FirstOrDefault(),
            IsLeeg = actief.Count == 0
        };
    }

    private string? Controleer(Bestellijn lijn)
    {
        if (string.IsNullOrWhiteSpace(lijn.Omschrijving))
        {
            return "Een bestellijn moet een omschrijving hebben.";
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
