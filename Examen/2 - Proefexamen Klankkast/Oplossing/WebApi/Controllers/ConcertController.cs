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
            return NotFound();
        }

        return Ok(concert);
    }

    [HttpGet("zaal/{zaalId}")]
    public async Task<ActionResult<List<Concert>>> GetPerZaal(int zaalId)
    {
        _logger.LogInformation("GET /concerten/zaal/{ZaalId}", zaalId);

        return Ok(await _concertRepository.GetByZaalIdAsync(zaalId));
    }

    [HttpGet("periode")]
    public async Task<ActionResult<List<Concert>>> GetInPeriode([FromQuery] DateTime van, [FromQuery] DateTime tot)
    {
        _logger.LogInformation("GET /concerten/periode, van {Van} tot {Tot}", van, tot);

        if (van > tot)
        {
            return Geweigerd("De begindatum ligt na de einddatum.");
        }

        List<Concert> concerten = await _concertRepository.GetInPeriodeAsync(van, tot);

        // enkel in het antwoord: we roepen nergens SaveChanges op
        foreach (Concert concert in concerten.Where(c => c.Datum.Hour < 18))
        {
            concert.Titel += " (matinee)";
        }

        return Ok(concerten);
    }

    [HttpGet("{id}/tickets")]
    public async Task<ActionResult<List<Ticket>>> GetTickets(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/tickets", id);

        return Ok(await _concertRepository.GetTicketsAsync(id));
    }

    [HttpGet("{id}/omzet")]
    public async Task<ActionResult> GetOmzet(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/omzet", id);

        double omzet = Math.Round(await _concertRepository.GetOmzetAsync(id), 2);

        return Ok(new { omzet });
    }

    [HttpGet("{id}/vrijeplaatsen")]
    public async Task<ActionResult> GetVrijePlaatsen(int id)
    {
        _logger.LogInformation("GET /concerten/{Id}/vrijeplaatsen", id);

        int? vrijePlaatsen = await _concertRepository.GetVrijePlaatsenAsync(id);

        if (vrijePlaatsen == null)
        {
            return NotFound();
        }

        return Ok(new { vrijePlaatsen });
    }

    [HttpPost]
    public async Task<ActionResult<Concert>> VoegToe(Concert concert)
    {
        _logger.LogInformation("POST /concerten");

        string? fout = await ControleerAsync(concert);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        Concert nieuw = await _concertRepository.CreateAsync(concert);

        return CreatedAtAction(nameof(GetById), new { id = nieuw.Id }, nieuw);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Wijzig(int id, Concert concert)
    {
        _logger.LogInformation("PUT /concerten/{Id}", id);

        // regel C gaat voor regel B: eerst 404, dan pas 400
        if (await _concertRepository.GetByIdAsync(id) == null)
        {
            return NotFound();
        }

        string? fout = await ControleerAsync(concert);
        if (fout != null)
        {
            return Geweigerd(fout);
        }

        await _concertRepository.UpdateAsync(id, concert);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Verwijder(int id)
    {
        _logger.LogInformation("DELETE /concerten/{Id}", id);

        if (await _concertRepository.GetByIdAsync(id) == null)
        {
            return NotFound();
        }

        int aantal = await _concertRepository.GetAantalVerkochtAsync(id);

        if (aantal >= 10)
        {
            return Geweigerd($"Concert {id} heeft al {aantal} tickets verkocht en kan niet geannuleerd worden.");
        }

        // de tickets verdwijnen mee: dat regelt Cascade
        await _concertRepository.DeleteAsync(id);

        return NoContent();
    }

    // regel B: null betekent dat alles in orde is
    private async Task<string?> ControleerAsync(Concert concert)
    {
        if (concert.TicketPrijs <= 0)
        {
            return "De ticketprijs moet groter zijn dan 0.";
        }

        if (!await _concertRepository.ZaalBestaatAsync(concert.ZaalId))
        {
            return $"Zaal {concert.ZaalId} bestaat niet.";
        }

        return null;
    }

    private BadRequestObjectResult Geweigerd(string reden)
    {
        _logger.LogWarning("400: {Reden}", reden);
        return BadRequest(reden);
    }
}
