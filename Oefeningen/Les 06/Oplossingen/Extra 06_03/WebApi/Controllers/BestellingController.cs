using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BestellingController : ControllerBase
{
    private readonly IBestellingRepository _bestellingRepository;
    private readonly IBestellijnRepository _bestellijnRepository;
    private readonly ILogger<BestellingController> _logger;

    public BestellingController(
        IBestellingRepository bestellingRepository,
        IBestellijnRepository bestellijnRepository,
        ILogger<BestellingController> logger)
    {
        _bestellingRepository = bestellingRepository;
        _bestellijnRepository = bestellijnRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Bestelling>>> GetAlle()
    {
        _logger.LogInformation("GET api/bestelling");

        return Ok(await _bestellingRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bestelling>> GetById(int id)
    {
        _logger.LogInformation("GET api/bestelling/{Id}", id);

        Bestelling? bestelling = await _bestellingRepository.GetByIdAsync(id);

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

        if (string.IsNullOrWhiteSpace(bestelling.Referentie))
        {
            return Geweigerd("Een bestelling moet een referentie hebben.");
        }

        if (string.IsNullOrWhiteSpace(bestelling.Klantnaam))
        {
            return Geweigerd("Een bestelling moet een klantnaam hebben.");
        }

        Bestelling nieuw = await _bestellingRepository.CreateAsync(bestelling);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/bestelling/{Id}", id);

        if (await _bestellingRepository.GetByIdAsync(id) == null)
        {
            _logger.LogError("Geen bestelling om te verwijderen met Id {Id}", id);
            return NotFound($"We vonden geen bestelling met Id {id}.");
        }

        if (await _bestellingRepository.HeeftLijnenAsync(id))
        {
            return Geweigerd("Deze bestelling heeft nog bestellijnen.");
        }

        await _bestellingRepository.DeleteAsync(id);

        return NoContent();
    }

    [HttpGet("{id}/fiche")]
    public async Task<ActionResult<BestelFiche>> GetFiche(int id)
    {
        _logger.LogInformation("GET api/bestelling/{Id}/fiche", id);

        if (await _bestellingRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        return Ok(await _bestellingRepository.GetFicheAsync(id));
    }

    [HttpDelete("{id}/lijnen")]
    public async Task<ActionResult<BestelFiche>> SchrapLijnen(int id)
    {
        _logger.LogInformation("DELETE api/bestelling/{Id}/lijnen", id);

        if (await _bestellingRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        if (!await _bestellijnRepository.HasAnyActiefInBestellingAsync(id))
        {
            return Geweigerd("Er zijn geen actieve bestellijnen om te schrappen.");
        }

        await _bestellijnRepository.SchrapAllesVanBestellingAsync(id);

        return Ok(await _bestellingRepository.GetFicheAsync(id));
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
}
