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
    public async Task<ActionResult<FietsAccessoireDetailsDto>> Koppel(FietsAccessoireWriteDto dto)
    {
        _logger.LogInformation("POST /fietsaccessoires");

        await ControleerAsync(dto);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        FietsAccessoire koppeling = dto.Adapt<FietsAccessoire>();

        int[] ids = await _uow.FietsAccessoireRepository.GetExistingIdsAsync();
        koppeling.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.FietsAccessoireRepository.Add(koppeling);
        await _uow.SaveChangesAsync();

        // opnieuw ophalen, met Include: zo staan de namen erbij
        FietsAccessoire? nieuw = await _uow.FietsAccessoireRepository.GetKoppelingMetDetailsAsync(koppeling.Id);

        return CreatedAtAction(nameof(GetDetails), new { id = koppeling.Id }, nieuw!.Adapt<FietsAccessoireDetailsDto>());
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

    // alle eigen controles samen: de balie ziet alle fouten in één keer
    private async Task ControleerAsync(FietsAccessoireWriteDto dto)
    {
        Fiets? fiets = await _uow.FietsRepository.GetByIdAsync(dto.FietsId);
        bool accessoireBestaat = await _uow.AccessoireRepository.ExistsAsync(dto.AccessoireId);

        if (fiets == null)
        {
            ModelState.AddModelError(nameof(dto.FietsId), $"We vonden geen fiets met Id {dto.FietsId}.");
        }
        else if (!fiets.IsBeschikbaar)
        {
            ModelState.AddModelError(nameof(dto.FietsId), "Een verhuurde fiets krijgt geen uitrusting bij.");
        }

        if (!accessoireBestaat)
        {
            ModelState.AddModelError(nameof(dto.AccessoireId), $"We vonden geen accessoire met Id {dto.AccessoireId}.");
        }

        if (fiets != null && accessoireBestaat && await _uow.FietsAccessoireRepository.BestaatKoppelingAsync(dto.FietsId, dto.AccessoireId))
        {
            ModelState.AddModelError(nameof(dto.AccessoireId), "Dit accessoire hoort al bij deze fiets.");
        }
    }
}
