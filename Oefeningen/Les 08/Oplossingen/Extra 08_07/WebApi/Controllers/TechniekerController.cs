using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("techniekers")]
public class TechniekerController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<TechniekerController> _logger;

    public TechniekerController(IUnitOfWork uow, ILogger<TechniekerController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Technieker>>> GetTechniekers()
    {
        _logger.LogInformation("GET /techniekers");

        return Ok((await _uow.TechniekerRepository.GetAllAsync()).OrderBy(x => x.Id));
    }

    [HttpGet("{id}/werkbon")]
    public async Task<ActionResult<Technieker>> GetWerkbon(int id)
    {
        _logger.LogInformation("GET /techniekers/{Id}/werkbon", id);

        Technieker? technieker = await _uow.TechniekerRepository.GetTechniekerMetHerstellingenAsync(id);

        if (technieker == null)
        {
            _logger.LogWarning("Geen technieker met Id {Id}", id);
            return NotFound();
        }

        return Ok(technieker);
    }
}
