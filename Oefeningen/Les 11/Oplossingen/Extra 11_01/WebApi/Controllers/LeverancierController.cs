using Microsoft.AspNetCore.Mvc;
using Mapster;
using WebApi.DTOs.Artikelen;
using WebApi.DTOs.Leveranciers;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeverancierController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<LeverancierController> _logger;

    public LeverancierController(IUnitOfWork uow, ILogger<LeverancierController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<LeverancierDto>>> GetAlle()
    {
        _logger.LogInformation("GET api/leverancier");

        return Ok((await _uow.LeverancierRepository.GetAllAsync()).OrderBy(x => x.Id).Adapt<List<LeverancierDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LeverancierDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/leverancier/{Id}", id);

        Leverancier? leverancier = await _uow.LeverancierRepository.GetByIdAsync(id);

        if (leverancier == null)
        {
            return NietGevonden(id);
        }

        return Ok(leverancier.Adapt<LeverancierDto>());
    }

    [HttpGet("{id}/artikelen")]
    public async Task<ActionResult<List<ArtikelDto>>> GetArtikelen(int id)
    {
        _logger.LogInformation("GET api/leverancier/{Id}/artikelen", id);

        if (!await _uow.LeverancierRepository.ExistsAsync(id))
        {
            return NietGevonden(id);
        }

        return Ok((await _uow.ArtikelRepository.GetByLeverancierAsync(id)).Adapt<List<ArtikelDto>>());
    }

    [HttpGet("{id}/artikelen/tellen")]
    public async Task<ActionResult> CountArtikelen(int id)
    {
        _logger.LogInformation("GET api/leverancier/{Id}/artikelen/tellen", id);

        if (!await _uow.LeverancierRepository.ExistsAsync(id))
        {
            return NietGevonden(id);
        }

        int count = await _uow.ArtikelRepository.CountByLeverancierAsync(id);

        return Ok(new { count });
    }

    [HttpPost]
    public async Task<ActionResult<LeverancierDto>> VoegToe(LeverancierWriteDto dto)
    {
        _logger.LogInformation("POST api/leverancier");

        ControleerDatum(dto);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Leverancier leverancier = dto.Adapt<Leverancier>();

        _uow.LeverancierRepository.Add(leverancier);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = leverancier.Id }, leverancier.Adapt<LeverancierDto>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, LeverancierWriteDto dto)
    {
        _logger.LogInformation("PUT api/leverancier/{Id}", id);

        Leverancier? bestaand = await _uow.LeverancierRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            _logger.LogWarning("Geen leverancier met Id {Id}", id);
            return NotFound($"Kan geen leverancier bijwerken met Id {id}, omdat deze niet bestaat.");
        }

        ControleerDatum(dto);

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        dto.Adapt(bestaand);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/leverancier/{Id}", id);

        Leverancier? leverancier = await _uow.LeverancierRepository.GetByIdAsync(id);

        if (leverancier == null)
        {
            _logger.LogError("Geen leverancier om te verwijderen met Id {Id}", id);
            return NotFound($"We vonden geen leverancier met Id {id}.");
        }

        // eerst kijken: anders weigert de database, en krijgt de client een 500
        if (await _uow.ArtikelRepository.HasAnyVanLeverancierAsync(id))
        {
            return Geweigerd("Deze leverancier levert nog artikelen.");
        }

        _uow.LeverancierRepository.Delete(leverancier);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<LeverancierDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET api/leverancier/{Id}/details", id);

        Leverancier? leverancier = await _uow.LeverancierRepository.GetLeverancierMetArtikelenAsync(id);

        if (leverancier == null)
        {
            return NietGevonden(id);
        }

        return Ok(leverancier.Adapt<LeverancierDetailsDto>());
    }

    [HttpGet("details")]
    public async Task<ActionResult<List<LeverancierDetailsDto>>> GetAlleDetails()
    {
        _logger.LogInformation("GET api/leverancier/details");

        return Ok((await _uow.LeverancierRepository.GetLeveranciersMetArtikelenAsync()).Adapt<List<LeverancierDetailsDto>>());
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen leverancier met Id {Id}", id);
        return NotFound($"We vonden geen leverancier met Id {id}.");
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }

    // een DateTime is nooit leeg: zonder datum is het 1 januari van het jaar 1
    private void ControleerDatum(LeverancierWriteDto dto)
    {
        if (dto.PartnerSinds == default)
        {
            ModelState.AddModelError(nameof(dto.PartnerSinds), "Geef de datum waarop de samenwerking begon.");
        }
    }
}
