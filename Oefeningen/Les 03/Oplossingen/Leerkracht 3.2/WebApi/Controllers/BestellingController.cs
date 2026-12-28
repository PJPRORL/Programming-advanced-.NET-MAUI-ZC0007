using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("bestellingen")]
public class BestellingController : ControllerBase
{
    private readonly IBestellingRepository _bestellingRepository;
    private readonly ILogger<BestellingController> _logger;

    public BestellingController(
        IBestellingRepository bestellingRepository,
        ILogger<BestellingController> logger)
    {
        _bestellingRepository = bestellingRepository;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Bestelling>> GetAlle()
    {
        _logger.LogInformation("GET /bestellingen");

        return Ok(_bestellingRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Bestelling> GetById(int id)
    {
        _logger.LogInformation("GET /bestellingen/{Id}", id);

        Bestelling? bestelling = _bestellingRepository.GetById(id);

        if (bestelling == null)
        {
            _logger.LogWarning("Geen bestelling gevonden met Id {Id}", id);
            return NotFound();
        }

        return Ok(bestelling);
    }

    [HttpPost]
    public ActionResult<Bestelling> Post(Bestelling bestelling)
    {
        Bestelling nieuw = _bestellingRepository.Create(bestelling);

        _logger.LogInformation("Bestelling aangemaakt met Id {Id}", nieuw.Id);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public ActionResult Put(int id, Bestelling bestelling)
    {
        _logger.LogInformation("PUT /bestellingen/{Id}", id);

        if (_bestellingRepository.GetById(id) == null)
        {
            _logger.LogWarning("Geen bestelling om bij te werken met Id {Id}", id);
            return NotFound();
        }

        _bestellingRepository.Update(id, bestelling);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        _logger.LogInformation("DELETE /bestellingen/{Id}", id);

        if (_bestellingRepository.GetById(id) == null)
        {
            _logger.LogError("Geen bestelling om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        _bestellingRepository.Delete(id);

        return NoContent();
    }
}
