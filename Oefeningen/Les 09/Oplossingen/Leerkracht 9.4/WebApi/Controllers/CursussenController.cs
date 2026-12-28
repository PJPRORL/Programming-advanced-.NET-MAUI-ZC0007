using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Cursussen;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/cursussen")]
public class CursussenController : ControllerBase
{
    private readonly IOpleidingRepository _opleidingRepository;
    private readonly ILogger<CursussenController> _logger;

    public CursussenController(
        IOpleidingRepository opleidingRepository,
        ILogger<CursussenController> logger)
    {
        _opleidingRepository = opleidingRepository;
        _logger = logger;
    }

    [HttpGet]
    public ActionResult<List<CursusDto>> GetAlle()
    {
        _logger.LogInformation("GET /api/cursussen");

        return Ok(_opleidingRepository.GetCursussen().Adapt<List<CursusDto>>());
    }
}
