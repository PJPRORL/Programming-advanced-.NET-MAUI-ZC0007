using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestellijnController : ControllerBase
{
    private readonly IBestellijnRepository _bestellijnRepository;
    private readonly IBestellingRepository _bestellingRepository;
    private readonly ILogger<BestellijnController> _logger;

    public BestellijnController(
        IBestellijnRepository bestellijnRepository,
        IBestellingRepository bestellingRepository,
        ILogger<BestellijnController> logger)
    {
        _bestellijnRepository = bestellijnRepository;
        _bestellingRepository = bestellingRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Bestellijn>>> GetActief()
    {
        _logger.LogInformation("GET api/bestellijn");

        return Ok(await _bestellijnRepository.GetActieveAsync());
    }

    [HttpGet("alles")]
    public async Task<ActionResult<List<Bestellijn>>> GetAlles()
    {
        _logger.LogInformation("GET api/bestellijn/alles");

        return Ok(await _bestellijnRepository.GetAllesAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bestellijn>> GetById(int id)
    {
        _logger.LogInformation("GET api/bestellijn/{Id}", id);

        Bestellijn? lijn = await _bestellijnRepository.GetByIdAsync(id);

        // geschrapt telt hier als "bestaat niet"
        if (lijn == null || !lijn.IsActief)
        {
            return NietGevonden($"We vonden geen actieve bestellijn met Id {id}.");
        }

        return Ok(lijn);
    }

    [HttpPost]
    public async Task<ActionResult<Bestellijn>> VoegToe(Bestellijn lijn)
    {
        _logger.LogInformation("POST api/bestellijn");

        string? fout = await ControleerAsync(lijn);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        Bestellijn nieuw = await _bestellijnRepository.CreateAsync(lijn);

        // de bestelling hoort niet in het antwoord
        nieuw.Bestelling = null;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Bestellijn lijn)
    {
        _logger.LogInformation("PUT api/bestellijn/{Id}", id);

        Bestellijn? bestaand = await _bestellijnRepository.GetByIdAsync(id);

        if (bestaand == null || !bestaand.IsActief)
        {
            return NietGevonden($"We vonden geen actieve bestellijn met Id {id}.");
        }

        string? fout = await ControleerAsync(lijn);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        await _bestellijnRepository.UpdateAsync(id, lijn);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Schrap(int id)
    {
        _logger.LogInformation("DELETE api/bestellijn/{Id}", id);

        Bestellijn? lijn = await _bestellijnRepository.GetByIdAsync(id);

        if (lijn == null || !lijn.IsActief)
        {
            _logger.LogError("Geen actieve bestellijn om te schrappen met Id {Id}", id);
            return NotFound($"Kan bestellijn met Id {id} niet schrappen, omdat deze niet gevonden is.");
        }

        await _bestellijnRepository.SchrapAsync(id);

        return NoContent();
    }

    [HttpPut("herstel/{id}")]
    public async Task<ActionResult> Herstel(int id)
    {
        _logger.LogInformation("PUT api/bestellijn/herstel/{Id}", id);

        Bestellijn? lijn = await _bestellijnRepository.GetByIdAsync(id);

        if (lijn == null)
        {
            return NietGevonden($"We vonden geen bestellijn met Id {id}.");
        }

        if (lijn.IsActief)
        {
            return Geweigerd("Deze bestellijn is niet geschrapt.");
        }

        await _bestellijnRepository.HerstelAsync(id);

        return NoContent();
    }

    [HttpGet("totaal")]
    public async Task<ActionResult<double>> GetTotaal()
    {
        _logger.LogInformation("GET api/bestellijn/totaal");

        return Ok(await _bestellijnRepository.GetTotaalActiefAsync());
    }

    [HttpGet("fiche")]
    public async Task<ActionResult<BestelFiche>> GetFiche()
    {
        _logger.LogInformation("GET api/bestellijn/fiche");

        return Ok(await _bestellijnRepository.GetFicheAsync());
    }

    [HttpGet("boven/{bedrag}")]
    public async Task<ActionResult<List<Bestellijn>>> GetBoven(double bedrag)
    {
        _logger.LogInformation("GET api/bestellijn/boven/{Bedrag}", bedrag);

        return Ok(await _bestellijnRepository.GetBovenAsync(bedrag));
    }

    [HttpGet("gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET api/bestellijn/gemiddelde");

        double gemiddelde = await _bestellijnRepository.GetGemiddeldeLijnwaardeAsync();

        return Ok(new { gemiddelde });
    }

    [HttpGet("klant/{klantnaam}/tellen")]
    public async Task<ActionResult> CountPerKlant(string klantnaam)
    {
        _logger.LogInformation("GET api/bestellijn/klant/{Klantnaam}/tellen", klantnaam);

        int count = await _bestellijnRepository.CountActiefByKlantAsync(klantnaam);

        return Ok(new { count });
    }

    [HttpDelete]
    public async Task<ActionResult<BestelFiche>> SchrapAlles()
    {
        _logger.LogInformation("DELETE api/bestellijn");

        if (!await _bestellijnRepository.HasAnyActiefAsync())
        {
            return Geweigerd("Er zijn geen actieve bestellijnen om te schrappen.");
        }

        await _bestellijnRepository.SchrapAllesAsync();

        return Ok(await _bestellijnRepository.GetFicheAsync());
    }

    private async Task<string?> ControleerAsync(Bestellijn lijn)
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

        if (await _bestellingRepository.GetByIdAsync(lijn.BestellingId) == null)
        {
            return $"We vonden geen bestelling met Id {lijn.BestellingId}.";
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
