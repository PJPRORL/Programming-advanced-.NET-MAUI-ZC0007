using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Uitleningen;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/uitleningen")]
public class UitleningenController : ControllerBase
{
    private readonly IUitleningRepository _uitleningRepository;
    private readonly IMateriaalRepository _materiaalRepository;
    private readonly ILogger<UitleningenController> _logger;

    public UitleningenController(
        IUitleningRepository uitleningRepository,
        IMateriaalRepository materiaalRepository,
        ILogger<UitleningenController> logger)
    {
        _uitleningRepository = uitleningRepository;
        _materiaalRepository = materiaalRepository;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public ActionResult<UitleningDto> GetById(int id)
    {
        _logger.LogInformation("GET /api/uitleningen/{Id}", id);

        Uitlening? uitlening = _uitleningRepository.GetById(id);

        if (uitlening == null)
        {
            _logger.LogWarning("Geen uitlening met Id {Id}", id);
            return NotFound();
        }

        return Ok(NaarDto(uitlening));
    }

    [HttpPost]
    public ActionResult<UitleningDto> VoegToe(UitleningWriteDto dto)
    {
        _logger.LogInformation("POST /api/uitleningen");

        // dit kan geen Data Annotation weten: we moeten het opzoeken
        if (_materiaalRepository.GetById(dto.MateriaalId) == null)
        {
            ModelState.AddModelError(nameof(dto.MateriaalId), $"We vonden geen materiaal met Id {dto.MateriaalId}.");
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Uitlening geweigerd");
            return ValidationProblem(ModelState);
        }

        Uitlening nieuw = _uitleningRepository.Create(dto.Adapt<Uitlening>());

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, NaarDto(nieuw));
    }

    // Uitlening kent enkel het nummer van het materiaal: de naam zoeken we erbij
    private UitleningDto NaarDto(Uitlening uitlening)
    {
        UitleningDto dto = uitlening.Adapt<UitleningDto>();
        dto.MateriaalNaam = _materiaalRepository.GetById(uitlening.MateriaalId)!.Naam;

        return dto;
    }
}
