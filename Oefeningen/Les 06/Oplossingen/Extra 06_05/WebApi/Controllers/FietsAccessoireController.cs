using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("fietsaccessoires")]
public class FietsAccessoireController : ControllerBase
{
    private readonly IFietsAccessoireRepository _fietsAccessoireRepository;
    private readonly IFietsRepository _fietsRepository;
    private readonly IAccessoireRepository _accessoireRepository;
    private readonly ILogger<FietsAccessoireController> _logger;

    public FietsAccessoireController(
        IFietsAccessoireRepository fietsAccessoireRepository,
        IFietsRepository fietsRepository,
        IAccessoireRepository accessoireRepository,
        ILogger<FietsAccessoireController> logger)
    {
        _fietsAccessoireRepository = fietsAccessoireRepository;
        _fietsRepository = fietsRepository;
        _accessoireRepository = accessoireRepository;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FietsAccessoire>> GetById(int id)
    {
        _logger.LogInformation("GET /fietsaccessoires/{Id}", id);

        FietsAccessoire? fietsAccessoire = await _fietsAccessoireRepository.GetByIdAsync(id);

        if (fietsAccessoire == null)
        {
            return NietGevonden(id);
        }

        return Ok(fietsAccessoire);
    }

    [HttpPost]
    public async Task<ActionResult<FietsAccessoire>> Koppel(FietsAccessoire fietsAccessoire)
    {
        _logger.LogInformation("POST /fietsaccessoires");

        int fietsId = fietsAccessoire.FietsId;
        int accessoireId = fietsAccessoire.AccessoireId;

        if (await _fietsRepository.GetByIdAsync(fietsId) == null)
        {
            return Geweigerd($"We vonden geen fiets met Id {fietsId}.");
        }

        if (await _accessoireRepository.GetByIdAsync(accessoireId) == null)
        {
            return Geweigerd($"We vonden geen accessoire met Id {accessoireId}.");
        }

        if (fietsAccessoire.Aantal < 1)
        {
            return Geweigerd("Het aantal moet minstens 1 zijn.");
        }

        if (await _fietsAccessoireRepository.BestaatKoppelingAsync(fietsId, accessoireId))
        {
            return Geweigerd("Dit accessoire hoort al bij deze fiets.");
        }

        FietsAccessoire nieuw = await _fietsAccessoireRepository.CreateAsync(fietsAccessoire);

        // EF Core hing de fiets en het accessoire er zelf aan: die horen niet in het antwoord
        nieuw.Fiets = null;
        nieuw.Accessoire = null;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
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
