using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("verblijven")]
public class VerblijfController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<VerblijfController> _logger;

    public VerblijfController(IUnitOfWork uow, ILogger<VerblijfController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Verblijf>>> GetAlle()
    {
        _logger.LogInformation("GET /verblijven");

        return Ok((await _uow.VerblijfRepository.GetAllAsync()).OrderBy(x => x.Id));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Verblijf>> GetById(int id)
    {
        _logger.LogInformation("GET /verblijven/{Id}", id);

        Verblijf? verblijf = await _uow.VerblijfRepository.GetByIdAsync(id);

        if (verblijf == null)
        {
            return NietGevonden(id);
        }

        return Ok(verblijf);
    }

    [HttpGet("{id}/dieren")]
    public async Task<ActionResult<List<Dier>>> GetDieren(int id)
    {
        _logger.LogInformation("GET /verblijven/{Id}/dieren", id);

        return Ok(await _uow.DierRepository.GetByVerblijfAsync(id));
    }

    [HttpGet("{id}/aantal")]
    public async Task<ActionResult> GetAantal(int id)
    {
        _logger.LogInformation("GET /verblijven/{Id}/aantal", id);

        int count = await _uow.DierRepository.CountByVerblijfAsync(id);

        return Ok(new { count });
    }

    [HttpPost]
    public async Task<ActionResult<Verblijf>> VoegToe(Verblijf verblijf)
    {
        _logger.LogInformation("POST /verblijven");

        if (string.IsNullOrWhiteSpace(verblijf.Naam))
        {
            return Geweigerd("Een verblijf moet een naam hebben.");
        }

        int[] ids = await _uow.VerblijfRepository.GetExistingIdsAsync();
        verblijf.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.VerblijfRepository.Add(verblijf);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = verblijf.Id }, verblijf);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Verblijf verblijf)
    {
        _logger.LogInformation("PUT /verblijven/{Id}", id);

        // enkel kijken of het bestaat: het object zelf halen we niet op
        if (!await _uow.VerblijfRepository.ExistsAsync(id))
        {
            return NietGevonden(id);
        }

        if (string.IsNullOrWhiteSpace(verblijf.Naam))
        {
            return Geweigerd("Een verblijf moet een naam hebben.");
        }

        verblijf.Id = id;
        _uow.VerblijfRepository.Update(verblijf);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /verblijven/{Id}", id);

        Verblijf? verblijf = await _uow.VerblijfRepository.GetByIdAsync(id);

        if (verblijf == null)
        {
            _logger.LogError("Geen verblijf om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (await _uow.DierRepository.HasAnyInVerblijfAsync(id))
        {
            return Geweigerd("Dit verblijf is niet leeg.");
        }

        _uow.VerblijfRepository.Delete(verblijf);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<Verblijf>> GetDetails(int id)
    {
        _logger.LogInformation("GET /verblijven/{Id}/details", id);

        Verblijf? verblijf = await _uow.VerblijfRepository.GetVerblijfMetDierenAsync(id);

        if (verblijf == null)
        {
            return NietGevonden(id);
        }

        return Ok(verblijf);
    }

    [HttpGet("details")]
    public async Task<ActionResult<List<Verblijf>>> GetAlleDetails()
    {
        _logger.LogInformation("GET /verblijven/details");

        return Ok(await _uow.VerblijfRepository.GetVerblijvenMetDierenAsync());
    }

    private NotFoundResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen verblijf met Id {Id}", id);
        return NotFound();
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }
}
