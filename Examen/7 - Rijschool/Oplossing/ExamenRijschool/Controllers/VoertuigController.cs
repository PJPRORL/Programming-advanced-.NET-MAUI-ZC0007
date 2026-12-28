using Microsoft.AspNetCore.Mvc;
using Mapster;
using ExamenRijschool.DTOs.Voertuigen;
using ExamenRijschool.Data;
using ExamenRijschool.Models;
using ExamenRijschool.Repositories;

namespace ExamenRijschool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VoertuigController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<VoertuigController> _logger;

    public VoertuigController(IUnitOfWork uow, ILogger<VoertuigController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<VoertuigDto>>> GetAlle()
    {
        _logger.LogInformation("GET api/Voertuig");

        return Ok(((await _uow.VoertuigRepository.GetAllAsync()).OrderBy(x => x.Id)).Adapt<List<VoertuigDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VoertuigDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/Voertuig/{Id}", id);

        Voertuig? voertuig = await _uow.VoertuigRepository.GetByIdAsync(id);

        if (voertuig == null)
        {
            return NietGevonden(id);
        }

        return Ok(voertuig.Adapt<VoertuigDto>());
    }

    [HttpPost]
    public async Task<ActionResult<VoertuigDto>> VoegToe(VoertuigWriteDto dto)
    {
        _logger.LogInformation("POST api/Voertuig");

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Voertuig voertuig = dto.Adapt<Voertuig>();

        // het Id uit de body telt niet: het hoogste plus één
        int[] ids = await _uow.VoertuigRepository.GetExistingIdsAsync();
        voertuig.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.VoertuigRepository.Add(voertuig);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = voertuig.Id }, voertuig.Adapt<VoertuigDto>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, VoertuigWriteDto dto)
    {
        _logger.LogInformation("PUT api/Voertuig/{Id}", id);

        // eerst 404, dan pas 400
        Voertuig? bestaand = await _uow.VoertuigRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            return NietGevonden(id);
        }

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
        _logger.LogInformation("DELETE api/Voertuig/{Id}", id);

        Voertuig? voertuig = await _uow.VoertuigRepository.GetByIdAsync(id);

        if (voertuig == null)
        {
            return NietGevonden(id);
        }

        if (await _uow.VoertuigRepository.WordtGebruiktAsync(id))
        {
            _logger.LogWarning("Voertuig {Id} wordt nog gebruikt", id);
            return BadRequest($"Voertuig {id} wordt nog gebruikt door een instructeur.");
        }

        _uow.VoertuigRepository.Delete(voertuig);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen voertuig met Id {Id}", id);
        return NotFound($"We vonden geen voertuig met Id {id}.");
    }
}
