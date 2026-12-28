using Microsoft.AspNetCore.Mvc;
using ExamenMuziekschool.Models;
using ExamenMuziekschool.Repositories;

namespace ExamenMuziekschool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstrumentController : ControllerBase
{
    private readonly IInstrumentRepository _instrumentRepository;
    private readonly ILogger<InstrumentController> _logger;

    public InstrumentController(
        IInstrumentRepository instrumentRepository,
        ILogger<InstrumentController> logger)
    {
        _instrumentRepository = instrumentRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Instrument>>> GetAlle()
    {
        _logger.LogInformation("GET api/Instrument");

        return Ok(await _instrumentRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Instrument>> GetById(int id)
    {
        _logger.LogInformation("GET api/Instrument/{Id}", id);

        Instrument? instrument = await _instrumentRepository.GetByIdAsync(id);

        if (instrument == null)
        {
            return NietGevonden(id);
        }

        return Ok(instrument);
    }

    [HttpPost]
    public async Task<ActionResult<Instrument>> VoegToe(Instrument instrument)
    {
        _logger.LogInformation("POST api/Instrument");

        Instrument nieuw = await _instrumentRepository.CreateAsync(instrument);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Instrument instrument)
    {
        _logger.LogInformation("PUT api/Instrument/{Id}", id);

        if (await _instrumentRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        await _instrumentRepository.UpdateAsync(id, instrument);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Instrument/{Id}", id);

        if (await _instrumentRepository.GetByIdAsync(id) == null)
        {
            return NietGevonden(id);
        }

        // eerst kijken: anders weigert de database, en krijgt de client een 500
        if (await _instrumentRepository.HeeftLeerlingenAsync(id))
        {
            _logger.LogWarning("Instrument {Id} heeft nog leerlingen", id);
            return BadRequest($"Instrument {id} heeft nog leerlingen en kan niet verwijderd worden.");
        }

        await _instrumentRepository.DeleteAsync(id);

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen instrument met Id {Id}", id);
        return NotFound($"We vonden geen instrument met Id {id}.");
    }
}
