using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;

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
}
