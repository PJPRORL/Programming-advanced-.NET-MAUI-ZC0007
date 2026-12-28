using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Tentoonstellingen;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/tentoonstellingen")]
public class TentoonstellingenController : ControllerBase
{
    private readonly ITentoonstellingRepository _tentoonstellingRepository;
    private readonly ILogger<TentoonstellingenController> _logger;

    public TentoonstellingenController(
        ITentoonstellingRepository tentoonstellingRepository,
        ILogger<TentoonstellingenController> logger)
    {
        _tentoonstellingRepository = tentoonstellingRepository;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public ActionResult<TentoonstellingDto> GetById(int id)
    {
        _logger.LogInformation("GET /api/tentoonstellingen/{Id}", id);

        Tentoonstelling? tentoonstelling = _tentoonstellingRepository.GetById(id);

        if (tentoonstelling == null)
        {
            _logger.LogWarning("Geen tentoonstelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(tentoonstelling.Adapt<TentoonstellingDto>());
    }

    [HttpPost]
    public ActionResult<TentoonstellingDto> VoegToe(TentoonstellingWriteDto dto)
    {
        // foute invoer komt hier niet: [ApiController] gaf al een 400
        Tentoonstelling tentoonstelling = dto.Adapt<Tentoonstelling>();
        tentoonstelling.Gepubliceerd = false;

        Tentoonstelling nieuw = _tentoonstellingRepository.Create(tentoonstelling);

        _logger.LogInformation("Tentoonstelling aangemaakt met Id {Id}", nieuw.Id);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw.Adapt<TentoonstellingDto>());
    }
}
