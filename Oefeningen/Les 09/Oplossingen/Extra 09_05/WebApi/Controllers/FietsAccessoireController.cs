using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.FietsAccessoires;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("fietsaccessoires")]
public class FietsAccessoireController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<FietsAccessoireController> _logger;

    public FietsAccessoireController(IUnitOfWork uow, ILogger<FietsAccessoireController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FietsAccessoireDto>> GetById(int id)
    {
        _logger.LogInformation("GET /fietsaccessoires/{Id}", id);

        FietsAccessoire? fietsAccessoire = await _uow.FietsAccessoireRepository.GetByIdAsync(id);

        if (fietsAccessoire == null)
        {
            return NietGevonden(id);
        }

        return Ok(fietsAccessoire.Adapt<FietsAccessoireDto>());
    }

    [HttpPost]
    public async Task<ActionResult<FietsAccessoireDto>> Koppel(FietsAccessoireWriteDto dto)
    {
        _logger.LogInformation("POST /fietsaccessoires");

        FietsAccessoire fietsAccessoire = dto.Adapt<FietsAccessoire>();

        int fietsId = fietsAccessoire.FietsId;
        int accessoireId = fietsAccessoire.AccessoireId;

        if (!await _uow.FietsRepository.ExistsAsync(fietsId))
        {
            return Geweigerd($"We vonden geen fiets met Id {fietsId}.");
        }

        if (!await _uow.AccessoireRepository.ExistsAsync(accessoireId))
        {
            return Geweigerd($"We vonden geen accessoire met Id {accessoireId}.");
        }

        if (fietsAccessoire.Aantal < 1)
        {
            return Geweigerd("Het aantal moet minstens 1 zijn.");
        }

        if (await _uow.FietsAccessoireRepository.BestaatKoppelingAsync(fietsId, accessoireId))
        {
            return Geweigerd("Dit accessoire hoort al bij deze fiets.");
        }

        int[] ids = await _uow.FietsAccessoireRepository.GetExistingIdsAsync();
        fietsAccessoire.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.FietsAccessoireRepository.Add(fietsAccessoire);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = fietsAccessoire.Id }, fietsAccessoire.Adapt<FietsAccessoireDto>());
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /fietsaccessoires/{Id}", id);

        FietsAccessoire? koppeling = await _uow.FietsAccessoireRepository.GetByIdAsync(id);

        if (koppeling == null)
        {
            _logger.LogError("Geen koppeling om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        _uow.FietsAccessoireRepository.Delete(koppeling);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<FietsAccessoireDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET /fietsaccessoires/{Id}/details", id);

        FietsAccessoire? koppeling = await _uow.FietsAccessoireRepository.GetKoppelingMetDetailsAsync(id);

        if (koppeling == null)
        {
            return NietGevonden(id);
        }

        return Ok(koppeling.Adapt<FietsAccessoireDetailsDto>());
    }

    private NotFoundResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen koppeling met Id {Id}", id);
        return NotFound();
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }
}
