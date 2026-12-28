using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Deelnemers;
using WebApi.DTOs.Inschrijvingen;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/deelnemers")]
public class DeelnemersController : ControllerBase
{
    private readonly IOpleidingRepository _opleidingRepository;
    private readonly ILogger<DeelnemersController> _logger;

    public DeelnemersController(
        IOpleidingRepository opleidingRepository,
        ILogger<DeelnemersController> logger)
    {
        _opleidingRepository = opleidingRepository;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public ActionResult<DeelnemerDto> GetById(int id)
    {
        _logger.LogInformation("GET /api/deelnemers/{Id}", id);

        Deelnemer? deelnemer = _opleidingRepository.GetDeelnemerById(id);

        if (deelnemer == null)
        {
            _logger.LogWarning("Geen deelnemer met Id {Id}", id);
            return NotFound();
        }

        return Ok(deelnemer.Adapt<DeelnemerDto>());
    }

    [HttpPost("{id}/inschrijvingen")]
    public ActionResult<InschrijvingDto> SchrijfIn(int id, InschrijvingCreateDto dto)
    {
        _logger.LogInformation("POST /api/deelnemers/{Id}/inschrijvingen", id);

        Deelnemer? deelnemer = _opleidingRepository.GetDeelnemerById(id);
        Cursus? cursus = _opleidingRepository.GetCursusById(dto.CursusId);

        if (deelnemer == null || cursus == null)
        {
            _logger.LogWarning("Deelnemer {Id} of cursus {CursusId} bestaat niet", id, dto.CursusId);
            return NotFound();
        }

        if (dto.AantalPlaatsen <= 0)
        {
            _logger.LogWarning("Ongeldig aantal plaatsen: {Aantal}", dto.AantalPlaatsen);
            return BadRequest("Het aantal plaatsen moet groter zijn dan 0.");
        }

        Inschrijving inschrijving = _opleidingRepository.SchrijfIn(deelnemer, cursus, dto.AantalPlaatsen);

        // een inschrijving heeft geen eigen GET: het adres is dat van de deelnemer
        return CreatedAtAction(nameof(GetById), new { id }, inschrijving.Adapt<InschrijvingDto>());
    }
}
