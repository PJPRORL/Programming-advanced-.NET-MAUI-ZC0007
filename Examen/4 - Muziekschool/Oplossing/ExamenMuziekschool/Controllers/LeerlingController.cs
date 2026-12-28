using Microsoft.AspNetCore.Mvc;
using ExamenMuziekschool.Models;
using ExamenMuziekschool.Repositories;

namespace ExamenMuziekschool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeerlingController : ControllerBase
{
    private readonly ILeerlingRepository _leerlingRepository;
    private readonly IInstrumentRepository _instrumentRepository;
    private readonly ILogger<LeerlingController> _logger;

    public LeerlingController(
        ILeerlingRepository leerlingRepository,
        IInstrumentRepository instrumentRepository,
        ILogger<LeerlingController> logger)
    {
        _leerlingRepository = leerlingRepository;
        _instrumentRepository = instrumentRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Leerling>>> GetAlle()
    {
        _logger.LogInformation("GET api/Leerling");

        return Ok(await _leerlingRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Leerling>> GetById(int id)
    {
        _logger.LogInformation("GET api/Leerling/{Id}", id);

        Leerling? leerling = await _leerlingRepository.GetByIdAsync(id);

        if (leerling == null)
        {
            return NietGevonden(id);
        }

        return Ok(leerling);
    }

    [HttpGet("naam/{naam}")]
    public async Task<ActionResult<List<Leerling>>> GetByNaam(string naam)
    {
        _logger.LogInformation("GET api/Leerling/naam/{Naam}", naam);

        return Ok(await _leerlingRepository.GetByNaamAsync(naam));
    }

    [HttpPost]
    public async Task<ActionResult<Leerling>> VoegToe(Leerling leerling)
    {
        _logger.LogInformation("POST api/Leerling");

        if (await _instrumentRepository.GetByIdAsync(leerling.InstrumentId) == null)
        {
            _logger.LogWarning("Geen instrument met Id {Id}", leerling.InstrumentId);
            return BadRequest($"We vonden geen instrument met Id {leerling.InstrumentId}.");
        }

        Leerling nieuw = await _leerlingRepository.CreateAsync(leerling);

        // we haalden de instrument net op, en EF Core hing ze eraan: dat hoort niet in het antwoord
        nieuw.Instrument = null;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Leerling leerling)
    {
        _logger.LogInformation("PUT api/Leerling/{Id}", id);

        if (await _leerlingRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        if (await _instrumentRepository.GetByIdAsync(leerling.InstrumentId) == null)
        {
            _logger.LogWarning("Geen instrument met Id {Id}", leerling.InstrumentId);
            return BadRequest($"We vonden geen instrument met Id {leerling.InstrumentId}.");
        }

        await _leerlingRepository.UpdateAsync(id, leerling);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Leerling/{Id}", id);

        if (await _leerlingRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _leerlingRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen leerling met Id {Id}", id);
        return NotFound($"We vonden geen leerling met Id {id}.");
    }
}
