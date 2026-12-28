using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Herstellingen;
using WebApi.DTOs.Techniekers;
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
    public async Task<ActionResult<List<TechniekerDto>>> GetTechniekers()
    {
        _logger.LogInformation("GET /techniekers");

        return Ok((await _uow.TechniekerRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<TechniekerDto>>());
    }

    [HttpGet("{id}/werkbon")]
    public async Task<ActionResult<WerkbonDto>> GetWerkbon(int id)
    {
        _logger.LogInformation("GET /techniekers/{Id}/werkbon", id);

        Technieker? technieker = await _uow.TechniekerRepository.GetTechniekerMetHerstellingenAsync(id);

        if (technieker == null)
        {
            _logger.LogWarning("Geen technieker met Id {Id}", id);
            return NotFound();
        }

        return Ok(technieker.Adapt<WerkbonDto>());
    }

    [HttpPost("{id}/herstellingen")]
    public async Task<ActionResult<HerstellingDto>> MeldAan(int id, HerstellingAanmeldDto dto)
    {
        _logger.LogInformation("POST /techniekers/{Id}/herstellingen", id);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        if (!await _uow.TechniekerRepository.ExistsAsync(id))
        {
            _logger.LogWarning("Geen technieker met Id {Id}", id);
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(dto.KlantNaam) || string.IsNullOrWhiteSpace(dto.Toestel)
            || string.IsNullOrWhiteSpace(dto.Probleem) || dto.Kostprijs < 0)
        {
            _logger.LogWarning("Herstelling geweigerd: een veld is leeg, of de kostprijs is negatief");
            return BadRequest();
        }

        Herstelling herstelling = dto.Adapt<Herstelling>();

        // wat de client niet mag kiezen, vult de API in
        int[] ids = await _uow.HerstellingRepository.GetExistingIdsAsync();
        herstelling.Id = ids.DefaultIfEmpty().Max() + 1;
        herstelling.Status = "Ontvangen";
        herstelling.TechniekerId = id;

        _uow.HerstellingRepository.Add(herstelling);
        await _uow.SaveChangesAsync();

        // het adres is dat van een andere controller: zet zijn naam erbij, zonder "Controller"
        return CreatedAtAction(nameof(HerstellingenController.GetHerstelling), "Herstellingen", new { id = herstelling.Id }, herstelling.Adapt<HerstellingDto>());
    }
}
