using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Bestellijnen;
using WebApi.DTOs.Bestellingen;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestellijnController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<BestellijnController> _logger;

    public BestellijnController(IUnitOfWork uow, ILogger<BestellijnController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<BestellijnDto>>> GetActief()
    {
        _logger.LogInformation("GET api/bestellijn");

        return Ok((await _uow.BestellijnRepository.GetActieveAsync()).Adapt<List<BestellijnDto>>());
    }

    [HttpGet("alles")]
    public async Task<ActionResult<List<BestellijnDto>>> GetAlles()
    {
        _logger.LogInformation("GET api/bestellijn/alles");

        return Ok((await _uow.BestellijnRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<BestellijnDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BestellijnDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/bestellijn/{Id}", id);

        // geschrapt telt hier als "bestaat niet"
        Bestellijn? lijn = await _uow.BestellijnRepository.GetActiefByIdAsync(id);

        if (lijn == null)
        {
            return NietGevonden($"We vonden geen actieve bestellijn met Id {id}.");
        }

        return Ok(lijn.Adapt<BestellijnDto>());
    }

    [HttpPost]
    public async Task<ActionResult<BestellijnDto>> VoegToe(BestellijnCreateDto dto)
    {
        _logger.LogInformation("POST api/bestellijn");

        await ControleerAsync(dto);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Bestellijn lijn = dto.Adapt<Bestellijn>();
        lijn.IsActief = true;

        _uow.BestellijnRepository.Add(lijn);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = lijn.Id }, lijn.Adapt<BestellijnDto>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, BestellijnUpdateDto dto)
    {
        _logger.LogInformation("PUT api/bestellijn/{Id}", id);

        // 1. bestaat ze? Anders 404, wat er ook in de body staat
        Bestellijn? bestaand = await _uow.BestellijnRepository.GetActiefByIdAsync(id);

        if (bestaand == null)
        {
            return NietGevonden($"We vonden geen actieve bestellijn met Id {id}.");
        }

        // 2. klopt de body?
        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        // 3. pas dan veranderen
        dto.Adapt(bestaand);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Schrap(int id)
    {
        _logger.LogInformation("DELETE api/bestellijn/{Id}", id);

        Bestellijn? lijn = await _uow.BestellijnRepository.GetActiefByIdAsync(id);

        if (lijn == null)
        {
            _logger.LogError("Geen actieve bestellijn om te schrappen met Id {Id}", id);
            return NotFound($"Kan bestellijn met Id {id} niet schrappen, omdat deze niet gevonden is.");
        }

        await _uow.BestellijnRepository.SchrapAsync(id);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("herstel/{id}")]
    public async Task<ActionResult> Herstel(int id)
    {
        _logger.LogInformation("PUT api/bestellijn/herstel/{Id}", id);

        Bestellijn? lijn = await _uow.BestellijnRepository.GetByIdAsync(id);

        if (lijn == null)
        {
            return NietGevonden($"We vonden geen bestellijn met Id {id}.");
        }

        if (lijn.IsActief)
        {
            return Geweigerd("Deze bestellijn is niet geschrapt.");
        }

        await _uow.BestellijnRepository.HerstelAsync(id);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("totaal")]
    public async Task<ActionResult<double>> GetTotaal()
    {
        _logger.LogInformation("GET api/bestellijn/totaal");

        return Ok(await _uow.BestellijnRepository.GetTotaalActiefAsync());
    }

    [HttpGet("fiche")]
    public async Task<ActionResult<BestelFiche>> GetFiche()
    {
        _logger.LogInformation("GET api/bestellijn/fiche");

        return Ok(await _uow.BestellijnRepository.GetFicheAsync());
    }

    [HttpGet("boven/{bedrag}")]
    public async Task<ActionResult<List<BestellijnDto>>> GetBoven(double bedrag)
    {
        _logger.LogInformation("GET api/bestellijn/boven/{Bedrag}", bedrag);

        return Ok((await _uow.BestellijnRepository.GetBovenAsync(bedrag)).Adapt<List<BestellijnDto>>());
    }

    [HttpGet("gemiddelde")]
    public async Task<ActionResult> GetGemiddelde()
    {
        _logger.LogInformation("GET api/bestellijn/gemiddelde");

        double gemiddelde = await _uow.BestellijnRepository.GetGemiddeldeLijnwaardeAsync();

        return Ok(new { gemiddelde });
    }

    [HttpGet("klant/{klantnaam}/tellen")]
    public async Task<ActionResult> CountPerKlant(string klantnaam)
    {
        _logger.LogInformation("GET api/bestellijn/klant/{Klantnaam}/tellen", klantnaam);

        int count = await _uow.BestellijnRepository.CountActiefByKlantAsync(klantnaam);

        return Ok(new { count });
    }

    [HttpDelete]
    public async Task<ActionResult<BestelFiche>> SchrapAlles()
    {
        _logger.LogInformation("DELETE api/bestellijn");

        if (!await _uow.BestellijnRepository.HasAnyActiefAsync())
        {
            return Geweigerd("Er zijn geen actieve bestellijnen om te schrappen.");
        }

        await _uow.BestellijnRepository.SchrapAllesAsync();
        await _uow.SaveChangesAsync();

        return Ok(await _uow.BestellijnRepository.GetFicheAsync());
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<BestellijnDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET api/bestellijn/{Id}/details", id);

        Bestellijn? lijn = await _uow.BestellijnRepository.GetActieveLijnMetBestellingAsync(id);

        if (lijn == null)
        {
            return NietGevonden($"We vonden geen actieve bestellijn met Id {id}.");
        }

        return Ok(lijn.Adapt<BestellijnDetailsDto>());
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

    private async Task ControleerAsync(BestellijnCreateDto dto)
    {
        // faalde een Data Annotation, dan zoeken we niets meer op. Is de JSON zelf fout, dan is dto null
        if (!ModelState.IsValid)
        {
            return;
        }

        if (!await _uow.BestellingRepository.ExistsAsync(dto.BestellingId))
        {
            ModelState.AddModelError(nameof(dto.BestellingId), $"We vonden geen bestelling met Id {dto.BestellingId}.");
        }
    }
}
