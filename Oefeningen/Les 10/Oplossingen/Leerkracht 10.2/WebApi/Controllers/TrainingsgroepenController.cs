using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Trainingsgroepen;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/trainingsgroepen")]
public class TrainingsgroepenController : ControllerBase
{
    private readonly ITrainingsgroepRepository _trainingsgroepRepository;
    private readonly ILogger<TrainingsgroepenController> _logger;

    public TrainingsgroepenController(
        ITrainingsgroepRepository trainingsgroepRepository,
        ILogger<TrainingsgroepenController> logger)
    {
        _trainingsgroepRepository = trainingsgroepRepository;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public ActionResult<TrainingsgroepDto> GetById(int id)
    {
        _logger.LogInformation("GET /api/trainingsgroepen/{Id}", id);

        Trainingsgroep? groep = _trainingsgroepRepository.GetById(id);

        if (groep == null)
        {
            _logger.LogWarning("Geen trainingsgroep met Id {Id}", id);
            return NotFound();
        }

        return Ok(groep.Adapt<TrainingsgroepDto>());
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, TrainingsgroepWriteDto dto)
    {
        _logger.LogInformation("PUT /api/trainingsgroepen/{Id}", id);

        Trainingsgroep? groep = _trainingsgroepRepository.GetById(id);

        if (groep == null)
        {
            _logger.LogWarning("Geen trainingsgroep met Id {Id}", id);
            return NotFound();
        }

        // Adapt in een bestaand object: Id en Actief staan niet in de DTO, dus die blijven
        dto.Adapt(groep);

        return NoContent();
    }
}
