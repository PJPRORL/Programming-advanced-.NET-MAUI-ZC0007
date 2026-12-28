using Microsoft.AspNetCore.Mvc;
using WebApi.Data;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("concerten")]
public class ConcertController : ControllerBase
{
    private readonly IUnitOfWork _uow;
    private readonly ILogger<ConcertController> _logger;

    public ConcertController(IUnitOfWork uow, ILogger<ConcertController> logger)
    {
        _uow = uow;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Concert>>> GetAlle()
    {
        _logger.LogInformation("GET /concerten");

        return Ok((await _uow.ConcertRepository.GetAllAsync()).OrderBy(x => x.Id));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Concert>> GetById(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}", id);

        Concert? concert = await _uow.ConcertRepository.GetByIdAsync(id);

        if (concert == null)
        {
            return NietGevonden(id);
        }

        return Ok(concert);
    }

    [HttpPost]
    public async Task<ActionResult<Concert>> VoegToe(Concert concert)
    {
        _logger.LogInformation("POST /concerten");

        if (string.IsNullOrWhiteSpace(concert.Titel))
        {
            return Geweigerd("Een concert moet een titel hebben.");
        }

        // geen datum in de body: dan is het 1 januari van het jaar 1
        if (concert.Datum == default)
        {
            return Geweigerd("Een concert moet een datum hebben.");
        }

        int[] ids = await _uow.ConcertRepository.GetExistingIdsAsync();
        concert.Id = ids.DefaultIfEmpty().Max() + 1;

        _uow.ConcertRepository.Add(concert);
        await _uow.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = concert.Id }, concert);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /concerten/{Id}", id);

        Concert? concert = await _uow.ConcertRepository.GetByIdAsync(id);

        if (concert == null)
        {
            _logger.LogError("Geen concert om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (await _uow.ConcertRepository.HeeftTicketsAsync(id))
        {
            return Geweigerd("Dit concert heeft nog tickets.");
        }

        _uow.ConcertRepository.Delete(concert);
        await _uow.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("{id}/tickets")]
    public async Task<ActionResult<List<Ticket>>> GetTickets(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/tickets", id);

        return Ok(await _uow.ConcertRepository.GetTicketsAsync(id));
    }

    [HttpGet("{id}/opbrengst")]
    public async Task<ActionResult> GetOpbrengst(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/opbrengst", id);

        double opbrengst = await _uow.ConcertRepository.GetOpbrengstAsync(id);

        return Ok(new { opbrengst });
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<Concert>> GetDetails(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/details", id);

        Concert? concert = await _uow.ConcertRepository.GetConcertMetTicketsAsync(id);

        if (concert == null)
        {
            return NietGevonden(id);
        }

        return Ok(concert);
    }

    [HttpGet("jaar/{jaar}")]
    public async Task<ActionResult<List<Concert>>> GetPerJaar(int jaar)
    {
        _logger.LogInformation("GET /concerten/jaar/{Jaar}", jaar);

        return Ok(await _uow.ConcertRepository.GetConcertenVanJaarAsync(jaar));
    }

    private NotFoundResult NietGevonden(int id)
    {
        _logger.LogWarning("Geen concert met Id {Id}", id);
        return NotFound();
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }
}
