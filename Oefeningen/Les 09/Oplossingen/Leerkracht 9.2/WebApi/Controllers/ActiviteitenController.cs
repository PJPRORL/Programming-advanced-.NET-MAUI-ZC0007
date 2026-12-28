using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Activiteiten;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/activiteiten")]
public class ActiviteitenController : ControllerBase
{
    private readonly IActiviteitRepository _activiteitRepository;
    private readonly ILogger<ActiviteitenController> _logger;

    public ActiviteitenController(
        IActiviteitRepository activiteitRepository,
        ILogger<ActiviteitenController> logger)
    {
        _activiteitRepository = activiteitRepository;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public ActionResult<ActiviteitDto> GetById(int id)
    {
        _logger.LogInformation("GET /api/activiteiten/{Id}", id);

        Activiteit? activiteit = _activiteitRepository.GetById(id);

        if (activiteit == null)
        {
            _logger.LogWarning("Geen activiteit met Id {Id}", id);
            return NotFound();
        }

        return Ok(activiteit.Adapt<ActiviteitDto>());
    }

    [HttpPost]
    public ActionResult<ActiviteitDto> VoegToe(ActiviteitCreateDto dto)
    {
        _logger.LogInformation("POST /api/activiteiten");

        // IsNullOrWhiteSpace: ook drie spaties telt als leeg
        if (string.IsNullOrWhiteSpace(dto.Naam) || string.IsNullOrWhiteSpace(dto.Beschrijving) || dto.MaximumDeelnemers <= 0)
        {
            _logger.LogWarning("Activiteit geweigerd");
            return BadRequest("Naam en beschrijving zijn verplicht, en er moet minstens één deelnemer kunnen komen.");
        }

        Activiteit activiteit = dto.Adapt<Activiteit>();

        // dit beslist de API, niet de client
        activiteit.Goedgekeurd = false;

        Activiteit nieuw = _activiteitRepository.Create(activiteit);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw.Adapt<ActiviteitDto>());
    }
}
