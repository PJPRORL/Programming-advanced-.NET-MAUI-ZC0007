using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestellingController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<BestellingController> _logger;

    public BestellingController(IUnitOfWork uow, ILogger<BestellingController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Bestelling>>> GetAlle()
    {
        _logger.LogInformation("GET api/bestelling");

        return Ok((await _uow.BestellingRepository.GetAllAsync()).OrderBy(x => x.Id));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bestelling>> GetById(int id)
    {
        _logger.LogInformation("GET api/bestelling/{Id}", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetByIdAsync(id);

        if (bestelling == null)
        {
            return NietGevonden(id);
        }

        return Ok(bestelling);
    }

    [HttpPost]
    public async Task<ActionResult<Bestelling>> VoegToe(Bestelling bestelling)
    {
        _logger.LogInformation("POST api/bestelling");

        string? fout = Controleer(bestelling);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        bestelling.Id = 0;

        _uow.BestellingRepository.Add(bestelling);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = bestelling.Id }, bestelling);
    }

    [HttpPost("volledig")]
    public async Task<ActionResult<Bestelling>> Plaats(Bestelling bestelling)
    {
        _logger.LogInformation("POST api/bestelling/volledig");

        // 1. alles controleren, vóór er iets verandert
        string? fout = Controleer(bestelling);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        if (bestelling.Bestellijnen == null || bestelling.Bestellijnen.Count == 0)
        {
            return Geweigerd("Een bestelling moet minstens één bestellijn hebben.");
        }

        foreach (Bestellijn lijn in bestelling.Bestellijnen)
        {
            fout = Lijncontrole.Controleer(lijn);
            if (fout != null)
            {
                return Geweigerd(fout);
            }

            lijn.Id = 0;
            lijn.IsActief = true;
        }

        // 2. de bestelling neemt haar lijnen mee, en EF Core vult hun BestellingId in
        bestelling.Id = 0;
        _uow.BestellingRepository.Add(bestelling);
        await _uow.SaveChangesAsync();

        // de lijnen gaan mee in het antwoord: IgnoreCycles breekt de kring af
        return CreatedAtAction(nameof(GetById), new { id = bestelling.Id }, bestelling);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/bestelling/{Id}", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetByIdAsync(id);

        if (bestelling == null)
        {
            _logger.LogError("Geen bestelling om te verwijderen met Id {Id}", id);
            return NotFound($"We vonden geen bestelling met Id {id}.");
        }

        if (await _uow.BestellingRepository.HeeftLijnenAsync(id))
        {
            return Geweigerd("Deze bestelling heeft nog bestellijnen.");
        }

        _uow.BestellingRepository.Delete(bestelling);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/fiche")]
    public async Task<ActionResult<BestelFiche>> GetFiche(int id)
    {
        _logger.LogInformation("GET api/bestelling/{Id}/fiche", id);

        if (!await _uow.BestellingRepository.ExistsAsync(id))
        {
            return NietGevonden(id);
        }

        return Ok(await _uow.BestellingRepository.GetFicheAsync(id));
    }

    [HttpDelete("{id}/lijnen")]
    public async Task<ActionResult<BestelFiche>> SchrapLijnen(int id)
    {
        _logger.LogInformation("DELETE api/bestelling/{Id}/lijnen", id);

        if (!await _uow.BestellingRepository.ExistsAsync(id))
        {
            return NietGevonden(id);
        }

        if (!await _uow.BestellijnRepository.HasAnyActiefInBestellingAsync(id))
        {
            return Geweigerd("Er zijn geen actieve bestellijnen om te schrappen.");
        }

        await _uow.BestellijnRepository.SchrapAllesVanBestellingAsync(id);
        await _uow.SaveChangesAsync();

        return Ok(await _uow.BestellingRepository.GetFicheAsync(id));
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<Bestelling>> GetDetails(int id)
    {
        _logger.LogInformation("GET api/bestelling/{Id}/details", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetBestellingMetLijnenAsync(id);

        if (bestelling == null)
        {
            return NietGevonden(id);
        }

        return Ok(bestelling);
    }

    [HttpGet("klant/{klantnaam}")]
    public async Task<ActionResult<List<Bestelling>>> GetPerKlant(string klantnaam)
    {
        _logger.LogInformation("GET api/bestelling/klant/{Klantnaam}", klantnaam);

        List<Bestelling> bestellingen = await _uow.BestellingRepository.GetBestellingenVanKlantAsync(klantnaam);

        if (bestellingen.Count == 0)
        {
            _logger.LogWarning("Geen bestellingen voor {Klantnaam}", klantnaam);
            return NotFound($"We vonden geen bestellingen voor {klantnaam}.");
        }

        return Ok(bestellingen);
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen bestelling met Id {Id}", id);
        return NotFound($"We vonden geen bestelling met Id {id}.");
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }

    private static string? Controleer(Bestelling bestelling)
    {
        if (string.IsNullOrWhiteSpace(bestelling.Referentie))
        {
            return "Een bestelling moet een referentie hebben.";
        }

        if (string.IsNullOrWhiteSpace(bestelling.Klantnaam))
        {
            return "Een bestelling moet een klantnaam hebben.";
        }

        return null;
    }
}
