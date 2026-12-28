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
    private readonly ICompatibiliteitRepository _compatibiliteitRepository;
    private readonly ILogger<VentilatorController> _logger;

    public VentilatorController(
        IVentilatorRepository ventilatorRepository,
        IWijzigingRepository wijzigingRepository,
        ICompatibiliteitRepository compatibiliteitRepository,
        ILogger<VentilatorController> logger)
    {
        _ventilatorRepository = ventilatorRepository;
        _wijzigingRepository = wijzigingRepository;
        _compatibiliteitRepository = compatibiliteitRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Ventilator>>> GetAlle()
    {
        _logger.LogInformation("GET api/ventilator");

        return Ok(await _ventilatorRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Ventilator>> GetById(int id)
    {
        _logger.LogInformation("GET api/ventilator/{Id}", id);

        Ventilator? ventilator = await _ventilatorRepository.GetByIdAsync(id);

        if (ventilator == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"We vonden geen ventilator met Id {id}.");
        }

        return Ok(ventilator);
    }

    [HttpPost]
    public async Task<ActionResult<Ventilator>> VoegToe(Ventilator ventilator)
    {
        _logger.LogInformation("POST api/ventilator");

        string? fout = Controleer(ventilator);
        if (fout != null)
        {
            _logger.LogWarning("Ventilator geweigerd: {Reden}", fout);
            return BadRequest(fout);
        }

        Ventilator nieuw = await _ventilatorRepository.CreateAsync(ventilator);
        await BewaarAsync("toegevoegd", nieuw.Id);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Ventilator ventilator)
    {
        _logger.LogInformation("PUT api/ventilator/{Id}", id);

        if (await _ventilatorRepository.GetByIdAsync(id) == null)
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

        await _ventilatorRepository.UpdateAsync(id, ventilator);
        await BewaarAsync("bijgewerkt", id);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/ventilator/{Id}", id);

        if (await _ventilatorRepository.GetByIdAsync(id) == null)
        {
            _logger.LogError("Geen ventilator met Id {Id}", id);
            return NotFound($"Kan ventilator met Id {id} niet verwijderen, omdat deze niet gevonden is.");
        }

        if (await _compatibiliteitRepository.HeeftKoppelingenAsync(id))
        {
            _logger.LogWarning("Ventilator {Id} past nog in een behuizing", id);
            return BadRequest("Deze ventilator past nog in een behuizing.");
        }

        await _ventilatorRepository.DeleteAsync(id);
        await BewaarAsync("verwijderd", id);

        return NoContent();
    }

    [HttpPut("vervang/{id}")]
    public async Task<ActionResult<Ventilator>> Vervang(int id, Ventilator ventilator)
    {
        _logger.LogInformation("PUT api/ventilator/vervang/{Id}", id);

        // 1. eerst alles controleren
        if (await _ventilatorRepository.GetByIdAsync(id) == null)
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
        // toevoegen, de koppelingen verhuizen, en dan pas verwijderen
        Ventilator nieuw = await _ventilatorRepository.CreateAsync(ventilator);
        await _compatibiliteitRepository.VerplaatsAsync(id, nieuw.Id);
        await _ventilatorRepository.DeleteAsync(id);
        await BewaarAsync("verwijderd", id);
        await BewaarAsync("toegevoegd", nieuw.Id);

        // na de laatste SaveChanges: EF Core hing de koppelingen er zelf aan
        nieuw.Compatibiliteiten = null;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpGet("historiek")]
    public async Task<ActionResult<List<Wijziging>>> GetHistoriek()
    {
        _logger.LogInformation("GET api/ventilator/historiek");

        return Ok(await _wijzigingRepository.GetAllAsync());
    }

    [HttpGet("prijzen")]
    public async Task<ActionResult> GetPrijzen()
    {
        _logger.LogInformation("GET api/ventilator/prijzen");

        return Ok(new
        {
            gemiddelde = await _ventilatorRepository.GetGemiddeldePrijsAsync(),
            laagste = await _ventilatorRepository.GetLaagstePrijsAsync(),
            hoogste = await _ventilatorRepository.GetHoogstePrijsAsync()
        });
    }

    [HttpGet("prijzen/verlichting/{verlichting}")]
    public async Task<ActionResult> GetPrijsPerVerlichting(string verlichting)
    {
        _logger.LogInformation("GET api/ventilator/prijzen/verlichting/{Verlichting}", verlichting);

        double gemiddelde = await _ventilatorRepository.GetGemiddeldePrijsByVerlichtingAsync(verlichting);

        return Ok(new { gemiddelde });
    }

    [HttpGet("historiek/tellen/{actie}")]
    public async Task<ActionResult> CountHistoriek(string actie)
    {
        _logger.LogInformation("GET api/ventilator/historiek/tellen/{Actie}", actie);

        int count = await _wijzigingRepository.CountByActieAsync(actie);

        return Ok(new { count });
    }

    private async Task BewaarAsync(string actie, int ventilatorId)
    {
        await _wijzigingRepository.CreateAsync(new Wijziging { Actie = actie, VentilatorId = ventilatorId });
    }

    // Geeft de foutboodschap terug, of null als alles in orde is.
    private string? Controleer(Ventilator ventilator)
    {
        if (string.IsNullOrWhiteSpace(ventilator.Merk))
        {
            return "Een ventilator moet een merk hebben.";
        }

        if (ventilator.Merk.Length > 50)
        {
            return "Het merk mag hoogstens 50 tekens lang zijn.";
        }

        if (ventilator.Verlichting.Length > 20)
        {
            return "De verlichting mag hoogstens 20 tekens lang zijn.";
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
