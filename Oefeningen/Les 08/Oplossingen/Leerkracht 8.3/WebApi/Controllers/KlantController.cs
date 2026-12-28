using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/klanten")]
public class KlantController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<KlantController> _logger;

    public KlantController(IUnitOfWork uow, ILogger<KlantController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet("{id}/bestellingen")]
    public async Task<ActionResult<Klant>> GetMetBestellingen(int id)
    {
        _logger.LogInformation("GET /api/klanten/{Id}/bestellingen", id);

        Klant? klant = await _uow.KlantRepository.GetKlantMetBestellingenAsync(id);

        if (klant == null)
        {
            _logger.LogWarning("Geen klant met Id {Id}", id);
            return NotFound();
        }

        return Ok(klant);
    }
}
