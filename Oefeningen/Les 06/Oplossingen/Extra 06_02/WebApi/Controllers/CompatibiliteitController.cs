using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompatibiliteitController : ControllerBase
{
    private readonly ICompatibiliteitRepository _compatibiliteitRepository;
    private readonly IBehuizingRepository _behuizingRepository;
    private readonly IVentilatorRepository _ventilatorRepository;
    private readonly ILogger<CompatibiliteitController> _logger;

    public CompatibiliteitController(
        ICompatibiliteitRepository compatibiliteitRepository,
        IBehuizingRepository behuizingRepository,
        IVentilatorRepository ventilatorRepository,
        ILogger<CompatibiliteitController> logger)
    {
        _compatibiliteitRepository = compatibiliteitRepository;
        _behuizingRepository = behuizingRepository;
        _ventilatorRepository = ventilatorRepository;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Compatibiliteit>> GetById(int id)
    {
        _logger.LogInformation("GET api/compatibiliteit/{Id}", id);

        Compatibiliteit? compatibiliteit = await _compatibiliteitRepository.GetByIdAsync(id);

        if (compatibiliteit == null)
        {
            return NietGevonden(id);
        }

        return Ok(compatibiliteit);
    }

    [HttpPost]
    public async Task<ActionResult<Compatibiliteit>> Koppel(Compatibiliteit compatibiliteit)
    {
        _logger.LogInformation("POST api/compatibiliteit");

        int behuizingId = compatibiliteit.BehuizingId;
        int ventilatorId = compatibiliteit.VentilatorId;

        if (await _behuizingRepository.GetByIdAsync(behuizingId) == null)
        {
            return Geweigerd($"We vonden geen behuizing met Id {behuizingId}.");
        }

        if (await _ventilatorRepository.GetByIdAsync(ventilatorId) == null)
        {
            return Geweigerd($"We vonden geen ventilator met Id {ventilatorId}.");
        }

        if (compatibiliteit.AantalPlaatsen < 1)
        {
            return Geweigerd("Het aantal plaatsen moet minstens 1 zijn.");
        }

        if (await _compatibiliteitRepository.BestaatKoppelingAsync(behuizingId, ventilatorId))
        {
            return Geweigerd("Deze ventilator is al gekoppeld aan deze behuizing.");
        }

        Compatibiliteit nieuw = await _compatibiliteitRepository.CreateAsync(compatibiliteit);

        // EF Core hing de behuizing en de ventilator er zelf aan: die horen niet in het antwoord
        nieuw.Behuizing = null;
        nieuw.Ventilator = null;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen compatibiliteit met Id {Id}", id);
        return NotFound($"We vonden geen compatibiliteit met Id {id}.");
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }
}
