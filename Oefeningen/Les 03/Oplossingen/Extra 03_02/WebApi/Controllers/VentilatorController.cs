using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VentilatorController : ControllerBase
{
    private readonly IVentilatorRepository _ventilatorRepository;
    private readonly IWijzigingRepository _wijzigingRepository;
    private readonly ILogger<VentilatorController> _logger;

    public VentilatorController(
        IVentilatorRepository ventilatorRepository,
        IWijzigingRepository wijzigingRepository,
        ILogger<VentilatorController> logger)
    {
        _ventilatorRepository = ventilatorRepository;
        _wijzigingRepository = wijzigingRepository;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<Ventilator>> GetAlle()
    {
        _logger.LogInformation("GET api/ventilator");

        return Ok(_ventilatorRepository.GetAll());
    }

    [HttpGet("{id}")]
    public ActionResult<Ventilator> GetById(int id)
    {
        _logger.LogInformation("GET api/ventilator/{Id}", id);

        Ventilator? ventilator = _ventilatorRepository.GetById(id);

        if (ventilator == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"We vonden geen ventilator met Id {id}.");
        }

        return Ok(ventilator);
    }

    [HttpPost]
    public ActionResult<Ventilator> VoegToe(Ventilator ventilator)
    {
        _logger.LogInformation("POST api/ventilator");

        string? fout = Controleer(ventilator);
        if (fout != null)
        {
            _logger.LogWarning("Ventilator geweigerd: {Reden}", fout);
            return BadRequest(fout);
        }

        Ventilator nieuw = _ventilatorRepository.Create(ventilator);
        Bewaar("toegevoegd", nieuw.Id);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, Ventilator ventilator)
    {
        _logger.LogInformation("PUT api/ventilator/{Id}", id);

        if (_ventilatorRepository.GetById(id) == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"Kan geen ventilator bijwerken met Id {id}, omdat deze niet bestaat.");
        }

        string? fout = Controleer(ventilator);
        if (fout != null)
        {
            _logger.LogWarning("Wijziging geweigerd: {Reden}", fout);
            return BadRequest(fout);
        }

        _ventilatorRepository.Update(id, ventilator);
        Bewaar("bijgewerkt", id);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/ventilator/{Id}", id);

        if (_ventilatorRepository.GetById(id) == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"Kan ventilator met Id {id} niet verwijderen, omdat deze niet gevonden is.");
        }

        _ventilatorRepository.Delete(id);
        Bewaar("verwijderd", id);

        return NoContent();
    }

    [HttpPut("vervang/{id}")]
    public ActionResult<Ventilator> Vervang(int id, Ventilator ventilator)
    {
        _logger.LogInformation("PUT api/ventilator/vervang/{Id}", id);

        // 1. eerst alles controleren
        if (_ventilatorRepository.GetById(id) == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"Kan ventilator met Id {id} niet vervangen, omdat deze niet gevonden is.");
        }

        string? fout = Controleer(ventilator);
        if (fout != null)
        {
            _logger.LogWarning("Vervanging geweigerd: {Reden}", fout);
            return BadRequest(fout);
        }

        // 2. pas daarna iets veranderen
        Ventilator nieuw = _ventilatorRepository.Create(ventilator);
        _ventilatorRepository.Delete(id);
        Bewaar("verwijderd", id);
        Bewaar("toegevoegd", nieuw.Id);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpGet("historiek")]
    public ActionResult<List<Wijziging>> GetHistoriek()
    {
        _logger.LogInformation("GET api/ventilator/historiek");

        return Ok(_wijzigingRepository.GetAll());
    }

    private void Bewaar(string actie, int ventilatorId)
    {
        _wijzigingRepository.Create(new Wijziging { Actie = actie, VentilatorId = ventilatorId });
    }

    // Geeft de foutboodschap terug, of null als alles in orde is.
    private string? Controleer(Ventilator ventilator)
    {
        if (string.IsNullOrWhiteSpace(ventilator.Merk))
        {
            return "Een ventilator moet een merk hebben.";
        }

        if (ventilator.AfmetingInMm != 120 && ventilator.AfmetingInMm != 140)
        {
            return "We verkopen enkel ventilatoren van 120 of 140 mm.";
        }

        if (ventilator.Prijs <= 0)
        {
            return "De prijs moet groter zijn dan 0.";
        }

        return null;
    }
}
