using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Accessoires;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("accessoires")]
public class AccessoireController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<AccessoireController> _logger;

    public AccessoireController(IUnitOfWork uow, ILogger<AccessoireController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<AccessoireDto>>> GetAlle()
    {
        _logger.LogInformation("GET /accessoires");

        return Ok((await _uow.AccessoireRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<AccessoireDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AccessoireDto>> GetById(int id)
    {
        _logger.LogInformation("GET /accessoires/{Id}", id);

        Accessoire? accessoire = await _uow.AccessoireRepository.GetByIdAsync(id);

        if (accessoire == null)
        {
            return NietGevonden(id);
        }

        return Ok(accessoire.Adapt<AccessoireDto>());
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /accessoires/{Id}", id);

        Accessoire? accessoire = await _uow.AccessoireRepository.GetByIdAsync(id);

        if (accessoire == null)
        {
            _logger.LogError("Geen accessoire om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (await _uow.FietsAccessoireRepository.HoortBijVerhuurdeFietsAsync(id))
        {
            _logger.LogWarning("Accessoire {Id} is op pad met een fiets", id);
            return BadRequest("Dit accessoire hoort bij een verhuurde fiets.");
        }

        // eerst de koppelingen, dan het accessoire, en dan alles samen bewaren
        foreach (FietsAccessoire koppeling in await _uow.FietsAccessoireRepository.GetByAccessoireIdAsync(id))
        {
            _uow.FietsAccessoireRepository.Delete(koppeling);
        }

        _uow.AccessoireRepository.Delete(accessoire);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<AccessoireDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET /accessoires/{Id}/details", id);

        Accessoire? accessoire = await _uow.AccessoireRepository.GetAccessoireMetFietsenAsync(id);

        if (accessoire == null)
        {
            return NietGevonden(id);
        }

        return Ok(accessoire.Adapt<AccessoireDetailsDto>());
    }

    private NotFoundResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen accessoire met Id {Id}", id);
        return NotFound();
    }
}
