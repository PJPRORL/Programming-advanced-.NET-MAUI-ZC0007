using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Compatibiliteiten;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompatibiliteitController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<CompatibiliteitController> _logger;

    public CompatibiliteitController(IUnitOfWork uow, ILogger<CompatibiliteitController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CompatibiliteitDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/compatibiliteit/{Id}", id);

        Compatibiliteit? compatibiliteit = await _uow.CompatibiliteitRepository.GetByIdAsync(id);

        if (compatibiliteit == null)
        {
            return NietGevonden(id);
        }

        return Ok(compatibiliteit.Adapt<CompatibiliteitDto>());
    }

    [HttpPost]
    public async Task<ActionResult<CompatibiliteitDto>> Koppel(CompatibiliteitWriteDto dto)
    {
        _logger.LogInformation("POST api/compatibiliteit");

        Compatibiliteit compatibiliteit = dto.Adapt<Compatibiliteit>();

        int behuizingId = compatibiliteit.BehuizingId;
        int ventilatorId = compatibiliteit.VentilatorId;

        if (!await _uow.BehuizingRepository.ExistsAsync(behuizingId))
        {
            return Geweigerd($"We vonden geen behuizing met Id {behuizingId}.");
        }

        if (!await _uow.VentilatorRepository.ExistsAsync(ventilatorId))
        {
            return Geweigerd($"We vonden geen ventilator met Id {ventilatorId}.");
        }

        if (compatibiliteit.AantalPlaatsen < 1)
        {
            return Geweigerd("Het aantal plaatsen moet minstens 1 zijn.");
        }

        if (await _uow.CompatibiliteitRepository.BestaatKoppelingAsync(behuizingId, ventilatorId))
        {
            return Geweigerd("Deze ventilator is al gekoppeld aan deze behuizing.");
        }

        compatibiliteit.Id = 0;

        _uow.CompatibiliteitRepository.Add(compatibiliteit);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = compatibiliteit.Id }, compatibiliteit.Adapt<CompatibiliteitDto>());
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/compatibiliteit/{Id}", id);

        Compatibiliteit? compatibiliteit = await _uow.CompatibiliteitRepository.GetByIdAsync(id);

        if (compatibiliteit == null)
        {
            _logger.LogError("Geen compatibiliteit om te verwijderen met Id {Id}", id);
            return NotFound($"We vonden geen compatibiliteit met Id {id}.");
        }

        _uow.CompatibiliteitRepository.Delete(compatibiliteit);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<CompatibiliteitDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET api/compatibiliteit/{Id}/details", id);

        Compatibiliteit? compatibiliteit = await _uow.CompatibiliteitRepository.GetCompatibiliteitMetDetailsAsync(id);

        if (compatibiliteit == null)
        {
            return NietGevonden(id);
        }

        return Ok(compatibiliteit.Adapt<CompatibiliteitDetailsDto>());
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
