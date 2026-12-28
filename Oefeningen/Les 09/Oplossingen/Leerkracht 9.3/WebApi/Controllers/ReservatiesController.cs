using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Reservaties;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/reservaties")]
public class ReservatiesController : ControllerBase
{
    private readonly IReservatieRepository _reservatieRepository;
    private readonly ILogger<ReservatiesController> _logger;

    public ReservatiesController(
        IReservatieRepository reservatieRepository,
        ILogger<ReservatiesController> logger)
    {
        _reservatieRepository = reservatieRepository;
        _logger = logger;
    }

    [HttpGet("{id}/overzicht")]
    public ActionResult<ReservatieOverzichtDto> GetOverzicht(int id)
    {
        _logger.LogInformation("GET /api/reservaties/{Id}/overzicht", id);

        Reservatie? reservatie = _reservatieRepository.GetById(id);

        if (reservatie == null)
        {
            _logger.LogWarning("Geen reservatie met Id {Id}", id);
            return NotFound();
        }

        // de berekeningen staan in MapperProfile
        return Ok(reservatie.Adapt<ReservatieOverzichtDto>());
    }
}
