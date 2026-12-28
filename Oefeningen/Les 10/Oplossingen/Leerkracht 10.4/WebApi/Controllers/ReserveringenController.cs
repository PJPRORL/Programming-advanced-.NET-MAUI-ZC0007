using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Reserveringen;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/reserveringen")]
public class ReserveringenController : ControllerBase
{
    private readonly IReserveringRepository _reserveringRepository;
    private readonly IApparaatRepository _apparaatRepository;
    private readonly ILogger<ReserveringenController> _logger;

    public ReserveringenController(
        IReserveringRepository reserveringRepository,
        IApparaatRepository apparaatRepository,
        ILogger<ReserveringenController> logger)
    {
        _reserveringRepository = reserveringRepository;
        _apparaatRepository = apparaatRepository;
        _logger = logger;
    }

    [HttpGet("{id}")]
    public ActionResult<ReserveringDto> GetById(int id)
    {
        _logger.LogInformation("GET /api/reserveringen/{Id}", id);

        Reservering? reservering = _reserveringRepository.GetById(id);

        if (reservering == null)
        {
            _logger.LogWarning("Geen reservering met Id {Id}", id);
            return NotFound();
        }

        return Ok(NaarDto(reservering));
    }

    [HttpPost]
    public ActionResult<ReserveringDto> VoegToe(ReserveringWriteDto dto)
    {
        _logger.LogInformation("POST /api/reserveringen");

        Controleer(dto, 0);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Reservering geweigerd");
            return ValidationProblem(ModelState);
        }

        Reservering nieuw = _reserveringRepository.Create(dto.Adapt<Reservering>());
        _apparaatRepository.GetById(nieuw.ApparaatId)!.Beschikbaar = false;

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, NaarDto(nieuw));
    }

    [HttpPut("{id}")]
    public ActionResult Wijzig(int id, ReserveringWriteDto dto)
    {
        _logger.LogInformation("PUT /api/reserveringen/{Id}", id);

        // eerst 404: daarom staat de automatische 400 uit in Program.cs
        Reservering? reservering = _reserveringRepository.GetById(id);

        if (reservering == null)
        {
            _logger.LogWarning("Geen reservering met Id {Id}", id);
            return NotFound();
        }

        // zijn eigen apparaat mag hij houden
        Controleer(dto, reservering.ApparaatId);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Wijziging geweigerd");
            return ValidationProblem(ModelState);
        }

        int oudApparaatId = reservering.ApparaatId;
        dto.Adapt(reservering);

        // het oude apparaat komt vrij, als niemand het nog gebruikt
        _apparaatRepository.GetById(oudApparaatId)!.Beschikbaar = !_reserveringRepository.WordtGebruikt(oudApparaatId);
        _apparaatRepository.GetById(reservering.ApparaatId)!.Beschikbaar = false;

        return NoContent();
    }

    // huidigApparaatId: het apparaat dat de reservering al heeft. Bij een nieuwe is dat 0
    private void Controleer(ReserveringWriteDto? dto, int huidigApparaatId)
    {
        // faalde een Data Annotation, dan zoeken we niets meer op
        if (dto == null || !ModelState.IsValid)
        {
            return;
        }

        Apparaat? apparaat = _apparaatRepository.GetById(dto.ApparaatId);

        if (apparaat == null)
        {
            ModelState.AddModelError(nameof(dto.ApparaatId), $"We vonden geen apparaat met Id {dto.ApparaatId}.");
        }
        else if (!apparaat.Beschikbaar && apparaat.Id != huidigApparaatId)
        {
            ModelState.AddModelError(nameof(dto.ApparaatId), $"{apparaat.Naam} is niet beschikbaar.");
        }
    }

    private ReserveringDto NaarDto(Reservering reservering)
    {
        Apparaat apparaat = _apparaatRepository.GetById(reservering.ApparaatId)!;

        ReserveringDto dto = reservering.Adapt<ReserveringDto>();
        dto.ApparaatNaam = apparaat.Naam;
        dto.Dagprijs = apparaat.Dagprijs;
        dto.TotaalPrijs = apparaat.Dagprijs * reservering.AantalDagen;

        return dto;
    }
}
