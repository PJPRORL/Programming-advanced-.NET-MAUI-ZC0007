using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.Configuration;
using WebApi.DTOs.Bestellingen;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;
using WebApi.Services;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestellingController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly IKlantkortingService _klantkortingService;
    private readonly ILogger<BestellingController> _logger;

    public BestellingController(IUnitOfWork uow, IKlantkortingService klantkortingService, ILogger<BestellingController> logger)
    {
        _uow = uow;
        _klantkortingService = klantkortingService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<BestellingDto>>> GetAlle()
    {
        _logger.LogInformation("GET api/bestelling");

        return Ok((await _uow.BestellingRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<BestellingDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BestellingDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/bestelling/{Id}", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetByIdAsync(id);

        if (bestelling == null)
        {
            return NietGevonden(id);
        }

        return Ok(bestelling.Adapt<BestellingDto>());
    }

    [HttpPost]
    public async Task<ActionResult<BestellingDto>> VoegToe(BestellingCreateDto dto)
    {
        _logger.LogInformation("POST api/bestelling");

        await ControleerReferentieAsync(dto?.Referentie);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Bestelling bestelling = dto!.Adapt<Bestelling>();

        _uow.BestellingRepository.Add(bestelling);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = bestelling.Id }, bestelling.Adapt<BestellingDto>());
    }

    [HttpPost("volledig")]
    public async Task<ActionResult<BestellingDetailsDto>> Plaats(BestellingVolledigCreateDto dto)
    {
        _logger.LogInformation("POST api/bestelling/volledig");

        // de regels van elke lijn staan op haar eigen DTO: ASP.NET Core kijkt ze allemaal na
        await ControleerReferentieAsync(dto?.Referentie);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Bestelling bestelling = dto!.Adapt<Bestelling>();

        foreach (Bestellijn lijn in bestelling.Bestellijnen!)
        {
            lijn.IsActief = true;
        }

        // de bestelling neemt haar lijnen mee: alles of niets
        _uow.BestellingRepository.Add(bestelling);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = bestelling.Id }, bestelling.Adapt<BestellingDetailsDto>());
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
    public async Task<ActionResult<BestellingDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET api/bestelling/{Id}/details", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetBestellingMetLijnenAsync(id);

        if (bestelling == null)
        {
            return NietGevonden(id);
        }

        return Ok(bestelling.Adapt<BestellingDetailsDto>());
    }

    [HttpGet("klant/{klantnaam}")]
    public async Task<ActionResult<KlantOverzichtDto>> GetPerKlant(string klantnaam)
    {
        _logger.LogInformation("GET api/bestelling/klant/{Klantnaam}", klantnaam);

        List<Bestelling> bestellingen = await _uow.BestellingRepository.GetBestellingenVanKlantAsync(klantnaam);

        if (bestellingen.Count == 0)
        {
            _logger.LogWarning("Geen bestellingen voor {Klantnaam}", klantnaam);
            return NotFound($"We vonden geen bestellingen voor {klantnaam}.");
        }

        // alle lijnen van alle bestellingen in één lijst
        List<Bestellijn> lijnen = bestellingen.SelectMany(b => b.Bestellijnen!).ToList();

        return Ok(new KlantOverzichtDto
        {
            Klantnaam = bestellingen[0].Klantnaam,
            AantalBestellingen = bestellingen.Count,
            TotaalActief = MapperProfile.Totaal(lijnen),
            Lijnen = lijnen.Adapt<List<KlantLijnDto>>()
        });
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

    private async Task ControleerReferentieAsync(string? referentie)
    {
        // faalde een Data Annotation, of is de JSON zelf fout? Dan zoeken we niets meer op
        if (!ModelState.IsValid || referentie == null)
        {
            return;
        }

        if (await _uow.BestellingRepository.ReferentieBestaatAsync(referentie))
        {
            ModelState.AddModelError("Referentie", $"De referentie {referentie} is al gebruikt.");
        }
    }

    [HttpGet("klant/{klantnaam}/korting/{bedrag}")]
    public async Task<ActionResult<KortingResultaat>> GetKorting(string klantnaam, decimal bedrag)
    {
        _logger.LogInformation("GET api/bestelling/klant/{Klantnaam}/korting/{Bedrag}", klantnaam, bedrag);

        if (bedrag < 0)
        {
            _logger.LogWarning("Negatief bedrag: {Bedrag}", bedrag);
            return BadRequest("Een bedrag kan niet negatief zijn.");
        }

        return Ok(await _klantkortingService.BerekenAsync(klantnaam, bedrag));
    }
}
