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
    public async Task<ActionResult<CompatibiliteitDetailsDto>> Koppel(CompatibiliteitWriteDto dto)
    {
        _logger.LogInformation("POST api/compatibiliteit");

        await ControleerAsync(dto);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Compatibiliteit compatibiliteit = dto.Adapt<Compatibiliteit>();

        _uow.CompatibiliteitRepository.Add(compatibiliteit);
        await _uow.SaveChangesAsync();

        // opnieuw ophalen, met Include: zo staan de namen erbij
        Compatibiliteit? nieuw = await _uow.CompatibiliteitRepository.GetCompatibiliteitMetDetailsAsync(compatibiliteit.Id);

        return CreatedAtAction(nameof(GetDetails), new { id = compatibiliteit.Id }, nieuw!.Adapt<CompatibiliteitDetailsDto>());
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

    private async Task ControleerAsync(CompatibiliteitWriteDto dto)
    {
        bool behuizingBestaat = await _uow.BehuizingRepository.ExistsAsync(dto.BehuizingId);
        bool ventilatorBestaat = await _uow.VentilatorRepository.ExistsAsync(dto.VentilatorId);

        if (!behuizingBestaat)
        {
            ModelState.AddModelError(nameof(dto.BehuizingId), $"We vonden geen behuizing met Id {dto.BehuizingId}.");
        }

        if (!ventilatorBestaat)
        {
            ModelState.AddModelError(nameof(dto.VentilatorId), $"We vonden geen ventilator met Id {dto.VentilatorId}.");
        }

        if (behuizingBestaat && ventilatorBestaat && await _uow.CompatibiliteitRepository.BestaatKoppelingAsync(dto.BehuizingId, dto.VentilatorId))
        {
            ModelState.AddModelError(nameof(dto.VentilatorId), "Deze ventilator is al gekoppeld aan deze behuizing.");
        }
    }
}
