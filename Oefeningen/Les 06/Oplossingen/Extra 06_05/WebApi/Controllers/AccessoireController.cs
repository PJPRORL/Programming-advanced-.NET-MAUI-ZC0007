using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("accessoires")]
public class AccessoireController : ControllerBase
{
    private readonly IAccessoireRepository _accessoireRepository;
    private readonly ILogger<AccessoireController> _logger;

    public AccessoireController(
        IAccessoireRepository accessoireRepository,
        ILogger<AccessoireController> logger)
    {
        _accessoireRepository = accessoireRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Accessoire>>> GetAlle()
    {
        _logger.LogInformation("GET /accessoires");

        return Ok(await _accessoireRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Accessoire>> GetById(int id)
    {
        _logger.LogInformation("GET /accessoires/{Id}", id);

        Accessoire? accessoire = await _accessoireRepository.GetByIdAsync(id);

        if (accessoire == null)
        {
            return NietGevonden(id);
        }

        return Ok(accessoire);
    }

    private NotFoundResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen accessoire met Id {Id}", id);
        return NotFound();
    }
}
