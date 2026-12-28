using Microsoft.AspNetCore.Mvc;
using Mapster;
using ExamenRijschool.DTOs.Instructeurs;
using ExamenRijschool.Data;
using ExamenRijschool.Models;
using ExamenRijschool.Repositories;

namespace ExamenRijschool.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InstructeurController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<InstructeurController> _logger;

    public InstructeurController(IUnitOfWork uow, ILogger<InstructeurController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<InstructeurDto>>> GetAlle()
    {
        _logger.LogInformation("GET api/Instructeur");

        return Ok(((await _uow.InstructeurRepository.GetAllAsync()).OrderBy(x => x.Id)).Adapt<List<InstructeurDto>>());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<InstructeurDto>> GetById(int id)
    {
        _logger.LogInformation("GET api/Instructeur/{Id}", id);

        Instructeur? instructeur = await _uow.InstructeurRepository.GetByIdAsync(id);

        if (instructeur == null)
        {
            return NietGevonden(id);
        }

        return Ok(instructeur.Adapt<InstructeurDto>());
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<InstructeurDetailsDto>> GetDetails(int id)
    {
        _logger.LogInformation("GET api/Instructeur/{Id}/details", id);

        Instructeur? instructeur = await _uow.InstructeurRepository.GetMetDetailsAsync(id);

        if (instructeur == null)
        {
            return NietGevonden(id);
        }

        return Ok(instructeur.Adapt<InstructeurDetailsDto>());
    }

    [HttpPost]
    public async Task<ActionResult<InstructeurDto>> VoegToe(InstructeurWriteDto dto)
    {
        _logger.LogInformation("POST api/Instructeur");

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Invoer geweigerd");
            return ValidationProblem(ModelState);
        }

        Instructeur instructeur = dto.Adapt<Instructeur>();

        // het Id uit de body telt niet: het hoogste plus één
        int[] ids = await _uow.InstructeurRepository.GetExistingIdsAsync();
        instructeur.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.InstructeurRepository.Add(instructeur);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = instructeur.Id }, instructeur.Adapt<InstructeurDto>());
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, InstructeurWriteDto dto)
    {
        _logger.LogInformation("PUT api/Instructeur/{Id}", id);

        // eerst 404, dan pas 400
        Instructeur? bestaand = await _uow.InstructeurRepository.GetByIdAsync(id);

        if (bestaand == null)
        {
            return NietGevonden(id);
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Wijziging geweigerd");
            return ValidationProblem(ModelState);
        }

        dto.Adapt(bestaand);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE api/Instructeur/{Id}", id);

        Instructeur? instructeur = await _uow.InstructeurRepository.GetByIdAsync(id);

        if (instructeur == null)
        {
            return NietGevonden(id);
        }

        if (await _uow.InstructeurRepository.CountLeerlingenAsync(id) > 0)
        {
            _logger.LogWarning("Instructeur {Id} heeft nog leerlingen", id);
            return BadRequest($"Instructeur {id} heeft nog leerlingen en kan niet verwijderd worden.");
        }

        _uow.InstructeurRepository.Delete(instructeur);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    private NotFoundObjectResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen instructeur met Id {Id}", id);
        return NotFound($"We vonden geen instructeur met Id {id}.");
    }
}
