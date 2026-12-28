using Microsoft.AspNetCore.Mvc;
using WebApi.Models;
using WebApi.Repositories;

namespace WebApi.Controllers;

[ApiController]
[Route("concerten")]
public class ConcertController : ControllerBase
{
    private readonly IConcertRepository _concertRepository;
    private readonly ILogger<ConcertController> _logger;

    public ConcertController(
        IConcertRepository concertRepository,
        ILogger<ConcertController> logger)
    {
        _concertRepository = concertRepository;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<Concert>>> GetAlle()
    {
        _logger.LogInformation("GET /concerten");

        return Ok(await _concertRepository.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Concert>> GetById(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}", id);

        Concert? concert = await _concertRepository.GetByIdAsync(id);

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

        Concert nieuw = await _concertRepository.CreateAsync(concert);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /concerten/{Id}", id);

        if (await _concertRepository.GetByIdAsync(id) == null)
        {
            _logger.LogError("Geen concert om te verwijderen met Id {Id}", id);
            return NotFound();
        }

        if (await _concertRepository.HeeftTicketsAsync(id))
        {
            return Geweigerd("Dit concert heeft nog tickets.");
        }

        await _concertRepository.DeleteAsync(id);

        return NoContent();
    }

    [HttpGet("{id}/tickets")]
    public async Task<ActionResult<List<Ticket>>> GetTickets(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/tickets", id);

        return Ok(await _concertRepository.GetTicketsAsync(id));
    }

    [HttpGet("{id}/opbrengst")]
    public async Task<ActionResult> GetOpbrengst(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/opbrengst", id);

        double opbrengst = await _concertRepository.GetOpbrengstAsync(id);

        return Ok(new { opbrengst });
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
