using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("evenementen")]
public class EvenementController : ControllerBase
{
    private readonly IEvenementRepository _evenementRepository;
    private readonly ILogger<EvenementController> _logger;

    public EvenementController(
        IEvenementRepository evenementRepository,
        ILogger<EvenementController> logger)
    {
        _evenementRepository = evenementRepository;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Evenement>> GetAlle()
    {
        _logger.LogInformation("GET /evenementen");

        return Ok(_evenementRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Evenement> GetById(int id)
    {
        _logger.LogInformation("GET /evenementen/{Id}", id);

        Evenement? evenement = _evenementRepository.GetById(id);

        if (evenement == null)
        {
            _logger.LogWarning("Geen evenement gevonden met Id {Id}", id);
            return NotFound();
        }

        return Ok(evenement);
    }

    [HttpGet("locatie/{locatie}")]
    public ActionResult<List<Evenement>> GetByLocatie(string locatie)
    {
        _logger.LogInformation("GET /evenementen/locatie/{Locatie}", locatie);

        return Ok(_evenementRepository.GetByLocatie(locatie) ?? new List<Evenement>());
    }

    [HttpPost]
    public ActionResult<Evenement> Post(Evenement evenement)
    {
        Evenement nieuw = _evenementRepository.Create(evenement);

        _logger.LogInformation("Evenement aangemaakt met Id {Id}", nieuw.Id);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public ActionResult Put(int id, Evenement evenement)
    {
        _logger.LogInformation("PUT /evenementen/{Id}", id);

        if (_evenementRepository.GetById(id) == null)
        {
            _logger.LogWarning("Geen evenement om bij te werken met Id {Id}", id);
            return NotFound();
        }

        _evenementRepository.Update(id, evenement);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        _logger.LogInformation("DELETE /evenementen/{Id}", id);

        if (_evenementRepository.GetById(id) == null)
        {
            _logger.LogError("Geen evenement om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        _evenementRepository.Delete(id);

        return NoContent();
    }
}
