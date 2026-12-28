using Microsoft.AspNetCore.Mvc;
using Mapster;
using ExamenRijschool.DTOs.Leerlingen;
using ExamenRijschool.Data;
using ExamenRijschool.Models;
using ExamenRijschool.Repositories;

namespace ExamenRijschool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeerlingController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<LeerlingController> _logger;

    public LeerlingController(IUnitOfWork uow, ILogger<LeerlingController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<LeerlingDto>>> GetAlle()
    {
        _logger.LogInformation("GET api/Leerling");

        return Ok((await _uow.LeerlingRepository.GetAlleMetInstructeurAsync()).Adapt<List<LeerlingDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LeerlingDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/Leerling/{Id}", id);

        Leerling? leerling = await _uow.LeerlingRepository.GetMetInstructeurAsync(id);

        if (leerling == null)
        {
            return NietGevonden(id);
        }

        return Ok(leerling.Adapt<LeerlingDto>());
    }

    [HttpGet("naam/{naam}")]
    public async Task<ActionResult<List<LeerlingDto>>> GetByNaam(string naam)
    {
        _logger.LogInformation("GET api/Leerling/naam/{Naam}", naam);

        return Ok((await _uow.LeerlingRepository.GetByNaamAsync(naam)).Adapt<List<LeerlingDto>>());
    }

    [HttpPost]
    public async Task<ActionResult<LeerlingDto>> VoegToe(LeerlingWriteDto dto)
    {
        _logger.LogInformation("POST api/Leerling");

        await ControleerAsync(dto, 0);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Leerling leerling = dto.Adapt<Leerling>();

        // het Id uit de body telt niet: het hoogste plus één
        int[] ids = await _uow.LeerlingRepository.GetExistingIdsAsync();
        leerling.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.LeerlingRepository.Add(leerling);
        await _uow.SaveChangesAsync();

        // opnieuw ophalen, met Include: zo staat de naam van de instructeur erbij
        Leerling? nieuw = await _uow.LeerlingRepository.GetMetInstructeurAsync(leerling.Id);

        return CreatedAtAction(nameof(GetById), new { id = leerling.Id }, nieuw!.Adapt<LeerlingDto>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, LeerlingWriteDto dto)
    {
        _logger.LogInformation("PUT api/Leerling/{Id}", id);

        // eerst 404, dan pas 400
        Leerling? bestaand = await _uow.LeerlingRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            return NietGevonden(id);
        }

        // zijn eigen instructeur mag hij houden
        await ControleerAsync(dto, bestaand.InstructeurId);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Wijziging geweigerd");
            return ValidationProblem(ModelState);
        }

        dto.Adapt(bestaand);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Leerling/{Id}", id);

        Leerling? leerling = await _uow.LeerlingRepository.GetByIdAsync(id);

        if (leerling == null)
        {
            return NietGevonden(id);
        }

        _uow.LeerlingRepository.Delete(leerling);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen leerling met Id {Id}", id);
        return NotFound($"We vonden geen leerling met Id {id}.");
    }

    // huidigInstructeurId: bij wie de leerling nu al is. Bij een nieuwe leerling is dat 0
    private async Task ControleerAsync(LeerlingWriteDto dto, int huidigInstructeurId)
    {
        // faalde een Data Annotation, dan zoeken we niets meer op
        if (!ModelState.IsValid)
        {
            return;
        }

        if (dto.Geboortedatum == default)
        {
            ModelState.AddModelError(nameof(dto.Geboortedatum), "Een leerling moet een geboortedatum hebben.");
        }

        if (!await _uow.InstructeurRepository.ExistsAsync(dto.InstructeurId))
        {
            ModelState.AddModelError(nameof(dto.InstructeurId), $"We vonden geen instructeur met Id {dto.InstructeurId}.");
        }
        else if (dto.InstructeurId != huidigInstructeurId && await _uow.InstructeurRepository.CountLeerlingenAsync(dto.InstructeurId) >= 3)
        {
            ModelState.AddModelError(nameof(dto.InstructeurId), $"Instructeur {dto.InstructeurId} begeleidt al drie leerlingen.");
        }
    }
}
