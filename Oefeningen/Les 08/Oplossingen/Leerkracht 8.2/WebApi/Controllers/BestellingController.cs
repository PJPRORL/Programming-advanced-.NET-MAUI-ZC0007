using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/bestellingen")]
public class BestellingController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<BestellingController> _logger;

    public BestellingController(IUnitOfWork uow, ILogger<BestellingController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Bestelling>> GetById(int id)
    {
        _logger.LogInformation("GET /api/bestellingen/{Id}", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetByIdAsync(id);

        if (bestelling == null)
        {
            _logger.LogWarning("Geen bestelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(bestelling);
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<Bestelling>> GetMetKlant(int id)
    {
        _logger.LogInformation("GET /api/bestellingen/{Id}/details", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetBestellingMetKlantAsync(id);

        if (bestelling == null)
        {
            _logger.LogWarning("Geen bestelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(bestelling);
    }

    [HttpGet("{id}/volledig")]
    public async Task<ActionResult<Bestelling>> GetVolledig(int id)
    {
        _logger.LogInformation("GET /api/bestellingen/{Id}/volledig", id);

        Bestelling? bestelling = await _uow.BestellingRepository.GetBestellingMetDetailsAsync(id);

        if (bestelling == null)
        {
            _logger.LogWarning("Geen bestelling met Id {Id}", id);
            return NotFound();
        }

        return Ok(bestelling);
    }
}
