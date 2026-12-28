using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Ventilatoren;
using WebApi.DTOs.Wijzigingen;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VentilatorController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<VentilatorController> _logger;

    public VentilatorController(IUnitOfWork uow, ILogger<VentilatorController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<VentilatorDto>>> GetAlle()
    {
        _logger.LogInformation("GET api/ventilator");

        return Ok((await _uow.VentilatorRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<VentilatorDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VentilatorDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/ventilator/{Id}", id);

        Ventilator? ventilator = await _uow.VentilatorRepository.GetByIdAsync(id);

        if (ventilator == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"We vonden geen ventilator met Id {id}.");
        }

        return Ok(ventilator.Adapt<VentilatorDto>());
    }

    [HttpPost]
    public async Task<ActionResult<VentilatorDto>> VoegToe(VentilatorWriteDto dto)
    {
        _logger.LogInformation("POST api/ventilator");

        Ventilator ventilator = dto.Adapt<Ventilator>();

        string? fout = Controleer(ventilator);
        if (fout != null)
        {
            _logger.LogWarning("Ventilator geweigerd: {Reden}", fout);
            return BadRequest(fout);
        }

        ventilator.Id = 0;

        _uow.VentilatorRepository.Add(ventilator);
        await _uow.SaveChangesAsync();

        // het Id bestaat pas na SaveChangesAsync: hier kan het niet in één keer
        Noteer("toegevoegd", ventilator.Id);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = ventilator.Id }, ventilator.Adapt<VentilatorDto>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, VentilatorWriteDto dto)
    {
        _logger.LogInformation("PUT api/ventilator/{Id}", id);

        Ventilator? bestaand = await _uow.VentilatorRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"Kan geen ventilator bijwerken met Id {id}, omdat deze niet bestaat.");
        }

        Ventilator ventilator = dto.Adapt<Ventilator>();

        string? fout = Controleer(ventilator);
        if (fout != null)
        {
            _logger.LogWarning("Wijziging geweigerd: {Reden}", fout);
            return BadRequest(fout);
        }

        dto.Adapt(bestaand);
        Noteer("bijgewerkt", id);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/ventilator/{Id}", id);

        Ventilator? ventilator = await _uow.VentilatorRepository.GetByIdAsync(id);

        if (ventilator == null)
        {
            _logger.LogError("Geen ventilator met Id {Id}", id);
            return NotFound($"Kan ventilator met Id {id} niet verwijderen, omdat deze niet gevonden is.");
        }

        if (await _uow.CompatibiliteitRepository.HeeftKoppelingenAsync(id))
        {
            _logger.LogWarning("Ventilator {Id} past nog in een behuizing", id);
            return BadRequest("Deze ventilator past nog in een behuizing.");
        }

        _uow.VentilatorRepository.Delete(ventilator);
        Noteer("verwijderd", id);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("vervang/{id}")]
    public async Task<ActionResult<VentilatorDto>> Vervang(int id, VentilatorWriteDto dto)
    {
        _logger.LogInformation("PUT api/ventilator/vervang/{Id}", id);

        // 1. eerst alles controleren
        Ventilator? oud = await _uow.VentilatorRepository.GetByIdAsync(id);

        if (oud == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"Kan ventilator met Id {id} niet vervangen, omdat deze niet gevonden is.");
        }

        Ventilator ventilator = dto.Adapt<Ventilator>();

        string? fout = Controleer(ventilator);
        if (fout != null)
        {
            _logger.LogWarning("Vervanging geweigerd: {Reden}", fout);
            return BadRequest(fout);
        }

        // 2. eerst de nieuwe bewaren: de koppelingen en de historiek hebben zijn Id nodig
        ventilator.Id = 0;
        _uow.VentilatorRepository.Add(ventilator);
        await _uow.SaveChangesAsync();

        // 3. al de rest samen: alles of niets
        await _uow.CompatibiliteitRepository.VerplaatsAsync(id, ventilator.Id);
        _uow.VentilatorRepository.Delete(oud);
        Noteer("verwijderd", id);
        Noteer("toegevoegd", ventilator.Id);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = ventilator.Id }, ventilator.Adapt<VentilatorDto>());
    }

    [HttpGet("historiek")]
    public async Task<ActionResult<List<WijzigingDto>>> GetHistoriek()
    {
        _logger.LogInformation("GET api/ventilator/historiek");

        return Ok((await _uow.WijzigingRepository.GetHistoriekAsync()).Adapt<List<WijzigingDto>>());
    }

    [HttpGet("prijzen")]
    public async Task<ActionResult> GetPrijzen()
    {
        _logger.LogInformation("GET api/ventilator/prijzen");

        return Ok(new
        {
            gemiddelde = await _uow.VentilatorRepository.GetGemiddeldePrijsAsync(),
            laagste = await _uow.VentilatorRepository.GetLaagstePrijsAsync(),
            hoogste = await _uow.VentilatorRepository.GetHoogstePrijsAsync()
        });
    }

    [HttpGet("prijzen/verlichting/{verlichting}")]
    public async Task<ActionResult> GetPrijsPerVerlichting(string verlichting)
    {
        _logger.LogInformation("GET api/ventilator/prijzen/verlichting/{Verlichting}", verlichting);

        double gemiddelde = await _uow.VentilatorRepository.GetGemiddeldePrijsByVerlichtingAsync(verlichting);

        return Ok(new { gemiddelde });
    }

    [HttpGet("historiek/tellen/{actie}")]
    public async Task<ActionResult> CountHistoriek(string actie)
    {
        _logger.LogInformation("GET api/ventilator/historiek/tellen/{Actie}", actie);

        int count = await _uow.WijzigingRepository.CountByActieAsync(actie);

        return Ok(new { count });
    }

    // klaarzetten: de historiek gaat mee met de volgende SaveChangesAsync
    private void Noteer(string actie, int ventilatorId)
    {
        _uow.WijzigingRepository.Add(new Wijziging { Actie = actie, VentilatorId = ventilatorId });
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

    [HttpGet("{id}/details")]
    public async Task<ActionResult<VentilatorDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET api/ventilator/{Id}/details", id);

        Ventilator? ventilator = await _uow.VentilatorRepository.GetVentilatorMetBehuizingenAsync(id);

        if (ventilator == null)
        {
            _logger.LogWarning("Geen ventilator met Id {Id}", id);
            return NotFound($"We vonden geen ventilator met Id {id}.");
        }

        return Ok(ventilator.Adapt<VentilatorDetailsDto>());
    }
}
